using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Context.Dtos;
using NovaCore.AI.Domain.Context;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Context;

public sealed class ContextFileService(
    IContextStore store,
    IObjectStorage storage,
    ITenantContext tenantContext,
    ICurrentUserService user,
    ContextAuditor auditor,
    ContextSettings settings,
    TimeProvider clock)
{
    #region Upload

    // Two step upload: the client sends bytes straight to storage, then confirms

    public async Task<UploadTicketDto> RequestUploadAsync(
        UploadInput input,
        CancellationToken ct = default)
    {
        var existing = await FindRepeatedAsync(input.IdempotencyKey, ct);
        if (existing is not null)
            return await SignAsync(existing, ct);

        ValidateUpload(input);
        var file = await PrepareFileAsync(input, ct);
        var versionNo = file.ReserveVersion();
        var key = ContextStorageKeys.ForVersion(
            TenantKey(),
            file.Id,
            versionNo);
        var version = ContextFileVersion.CreatePending(
            file.Id,
            versionNo,
            key,
            input.ContentType.Trim(),
            input.Size,
            input.IdempotencyKey,
            clock.GetUtcNow().UtcDateTime + settings.PendingTtl,
            user.GetUserId());
        store.Add(version);
        auditor.Record(
            "file.upload-requested",
            "file",
            file.Id,
            $"v{versionNo}");
        await store.SaveAsync(ct);

        return await SignAsync(version, ct);
    }

    public async Task<ContextFile> ConfirmUploadAsync(
        Guid fileId,
        int versionNo,
        CancellationToken ct = default)
    {
        var file = await GetAsync(fileId, ct, allowPending: true);
        var version = await store.FindVersionAsync(fileId, versionNo, ct)
            ?? throw new NotFoundException(nameof(ContextFileVersion), versionNo);
        if (version.Status == VersionStatus.Committed) return file;

        var now = clock.GetUtcNow().UtcDateTime;
        if (version.Status == VersionStatus.Failed || version.ExpiresAt < now)
            throw new ConflictException("The upload expired; request a new one.");

        var stored = await storage.HeadAsync(version.StorageKey, ct)
            ?? throw new ConflictException("No content was uploaded for this version.");
        var isSizeValid = stored.Size > 0 && stored.Size <= settings.MaxUploadBytes;
        if (!isSizeValid)
            await RejectAsync(
                version,
                ct);

        version.Commit(stored.Size);
        file.Activate(
            versionNo,
            stored.Size,
            version.ContentType);
        auditor.Record(
            "file.uploaded",
            "file",
            fileId,
            $"v{versionNo}, {stored.Size} bytes");
        await store.SaveAsync(ct);

        return file;
    }

    #endregion

    #region Download

    // Short-lived URLs; the permanent key never leaves the service

    public async Task<DownloadTicketDto> RequestDownloadAsync(
        Guid fileId,
        int? versionNo,
        CancellationToken ct = default)
    {
        var file = await GetAsync(fileId, ct);
        var number = versionNo ?? file.CurrentVersion;
        var version = await store.FindVersionAsync(fileId, number, ct);
        var isReady = version is not null && version.Status == VersionStatus.Committed;
        if (!isReady)
            throw new NotFoundException(nameof(ContextFileVersion), number);

        var url = await storage.CreateDownloadUrlAsync(
            version!.StorageKey,
            file.Name,
            settings.UrlLifetime,
            ct);

        return new DownloadTicketDto(url.Url, url.ExpiresAt);
    }

    #endregion

    #region Edit

    // Name, place, classification and removal

    public async Task<ContextFile> RenameAsync(
        Guid id,
        string name,
        CancellationToken ct = default)
    {
        var file = await GetAsync(id, ct);
        var cleanName = ContextNames.Validate(name, "Name");
        await EnsureNameFreeAsync(
            file.FolderId,
            cleanName,
            id,
            ct);

        file.Rename(cleanName);
        auditor.Record(
            "file.renamed",
            "file",
            id,
            cleanName);
        await store.SaveAsync(ct);

        return file;
    }

    public async Task<ContextFile> MoveAsync(
        Guid id,
        Guid? folderId,
        CancellationToken ct = default)
    {
        var file = await GetAsync(id, ct);
        await EnsureFolderAsync(folderId, ct);
        await EnsureNameFreeAsync(
            folderId,
            file.Name,
            id,
            ct);

        file.MoveTo(folderId);
        auditor.Record(
            "file.moved",
            "file",
            id,
            folderId?.ToString("N"));
        await store.SaveAsync(ct);

        return file;
    }

    public async Task<ContextFile> ClassifyAsync(
        Guid id,
        string? category,
        IEnumerable<string>? tags,
        CancellationToken ct = default)
    {
        var file = await GetAsync(id, ct);
        file.Classify(category, tags);
        auditor.Record(
            "file.classified",
            "file",
            id);
        await store.SaveAsync(ct);

        return file;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var file = await GetAsync(id, ct);
        file.MarkDeleted();
        auditor.Record(
            "file.deleted",
            "file",
            id);
        await store.SaveAsync(ct);
    }

    #endregion

    #region Read

    // Single file, versions and search

    public async Task<ContextFile> GetAsync(
        Guid id,
        CancellationToken ct = default,
        bool allowPending = false)
    {
        var file = await store.FindFileAsync(id, ct);
        var isVisible = file is not null
            && (file.Status == ResourceStatus.Active || (allowPending && file.Status == ResourceStatus.Pending));
        if (!isVisible)
            throw new NotFoundException(nameof(ContextFile), id);

        return file!;
    }

    public async Task<ContextFileVersion[]> ListVersionsAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await GetAsync(id, ct);
        var versions = await store.ListVersionsAsync(id, ct);

        return [.. versions.Where(x => x.Status == VersionStatus.Committed)];
    }

    public Task<PaginatedResult<ContextFile>> SearchAsync(
        ContextSearchCriteria criteria,
        CancellationToken ct = default)
        => store.SearchFilesAsync(
            criteria with
            {
                Page = Math.Max(1, criteria.Page),
                PageSize = Math.Clamp(criteria.PageSize, 1, 100),
            },
            ct);

    #endregion

    private string TenantKey()
        => tenantContext.TenantId?.ToString("N") ?? "host";

    private async Task<ContextFileVersion?> FindRepeatedAsync(
        string? idempotencyKey,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey)) return null;

        var version = await store.FindVersionByKeyAsync(idempotencyKey.Trim(), ct);
        var isReusable = version is not null
            && version.Status == VersionStatus.Pending
            && version.ExpiresAt > clock.GetUtcNow().UtcDateTime;

        return isReusable ? version : null;
    }

    private void ValidateUpload(UploadInput input)
    {
        if (input.Size <= 0 || input.Size > settings.MaxUploadBytes)
            throw new BadRequestException($"Size must be between 1 and {settings.MaxUploadBytes} bytes.");

        if (!settings.Allows(input.ContentType))
            throw new BadRequestException($"Content type '{input.ContentType}' is not allowed.");
    }

    private async Task<ContextFile> PrepareFileAsync(
        UploadInput input,
        CancellationToken ct)
    {
        if (input.FileId is not null)
            return await GetAsync(input.FileId.Value, ct);

        var name = ContextNames.Validate(input.Name, "Name");
        await EnsureFolderAsync(input.FolderId, ct);
        await EnsureNameFreeAsync(
            input.FolderId,
            name,
            null,
            ct);

        var file = ContextFile.CreatePending(
            input.FolderId,
            name,
            input.ContentType.Trim());
        store.Add(file);

        return file;
    }

    private async Task<UploadTicketDto> SignAsync(
        ContextFileVersion version,
        CancellationToken ct)
    {
        var lifetime = settings.UrlLifetime;
        var signed = await storage.CreateUploadUrlAsync(
            version.StorageKey,
            version.ContentType,
            lifetime,
            ct);

        return new UploadTicketDto(
            version.FileId,
            version.VersionNo,
            signed.Url,
            signed.Headers,
            signed.ExpiresAt);
    }

    private async Task RejectAsync(
        ContextFileVersion version,
        CancellationToken ct)
    {
        await storage.DeleteAsync(version.StorageKey, ct);
        version.Fail();
        await store.SaveAsync(ct);

        throw new BadRequestException($"Uploaded size must be between 1 and {settings.MaxUploadBytes} bytes.");
    }

    private async Task EnsureFolderAsync(
        Guid? folderId,
        CancellationToken ct)
    {
        if (folderId is null) return;

        var folder = await store.FindFolderAsync(folderId.Value, ct);
        var isMissing = folder is null || folder.Status != ResourceStatus.Active;
        if (isMissing)
            throw new NotFoundException(nameof(ContextFolder), folderId);
    }

    private async Task EnsureNameFreeAsync(
        Guid? folderId,
        string name,
        Guid? exceptId,
        CancellationToken ct)
    {
        var taken = await store.FileNameTakenAsync(
            folderId,
            name,
            exceptId,
            ct);
        if (taken)
            throw new ConflictException($"A file named '{name}' already exists here.");
    }
}
