using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Commands.RequestUpload;

public sealed class RequestUploadHandler(
    IContextStore store,
    IObjectStorage storage,
    ITenantContext tenantContext,
    ICurrentUserService user,
    ContextFileLookup files,
    ContextAuditor auditor,
    ContextSettings settings,
    TimeProvider clock) : ICommandHandler<RequestUploadCommand, UploadTicketDto>
{
    public async Task<UploadTicketDto> Handle(
        RequestUploadCommand request,
        CancellationToken ct = default)
    {
        var existing = await FindRepeatedAsync(request.IdempotencyKey, ct);
        if (existing is not null)
            return await SignAsync(existing, ct);

        ValidateUpload(request);
        var file = await PrepareFileAsync(request, ct);
        var versionNo = file.ReserveVersion();
        var key = ContextStorageKeys.ForVersion(
            tenantContext.TenantId?.ToString("N") ?? "host",
            file.Id,
            versionNo);
        var version = ContextFileVersion.CreatePending(
            file.Id,
            versionNo,
            key,
            request.ContentType.Trim(),
            request.Size,
            request.IdempotencyKey,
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

    private void ValidateUpload(RequestUploadCommand request)
    {
        if (request.Size <= 0 || request.Size > settings.MaxUploadBytes)
            throw new BadRequestException($"Size must be between 1 and {settings.MaxUploadBytes} bytes.");

        if (!settings.Allows(request.ContentType))
            throw new BadRequestException($"Content type '{request.ContentType}' is not allowed.");
    }

    private async Task<ContextFile> PrepareFileAsync(
        RequestUploadCommand request,
        CancellationToken ct)
    {
        if (request.FileId is not null)
            return await files.GetAsync(request.FileId.Value, ct);

        var name = ContextNames.Validate(request.Name, "Name");
        await files.EnsureFolderAsync(request.FolderId, ct);
        await files.EnsureNameFreeAsync(
            request.FolderId,
            name,
            null,
            ct);

        var file = ContextFile.CreatePending(
            request.FolderId,
            name,
            request.ContentType.Trim());
        store.Add(file);

        return file;
    }

    private async Task<UploadTicketDto> SignAsync(
        ContextFileVersion version,
        CancellationToken ct)
    {
        var signed = await storage.CreateUploadUrlAsync(
            version.StorageKey,
            version.ContentType,
            settings.UrlLifetime,
            ct);

        return new UploadTicketDto(
            version.FileId,
            version.VersionNo,
            signed.Url,
            signed.Headers,
            signed.ExpiresAt);
    }
}
