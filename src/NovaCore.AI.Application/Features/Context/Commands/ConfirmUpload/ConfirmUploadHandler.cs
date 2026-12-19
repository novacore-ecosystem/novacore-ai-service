using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Commands.ConfirmUpload;

public sealed class ConfirmUploadHandler(
    IContextStore store,
    IObjectStorage storage,
    ContextFileLookup files,
    ContextAuditor auditor,
    ContextSettings settings,
    TimeProvider clock) : ICommandHandler<ConfirmUploadCommand, ContextFile>
{
    public async Task<ContextFile> Handle(
        ConfirmUploadCommand request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(
            request.FileId,
            ct,
            allowPending: true);
        var version = await store.FindVersionAsync(request.FileId, request.VersionNo, ct)
            ?? throw new NotFoundException(nameof(ContextFileVersion), request.VersionNo);
        if (version.Status == VersionStatus.Committed) return file;

        var now = clock.GetUtcNow().UtcDateTime;
        if (version.Status == VersionStatus.Failed || version.ExpiresAt < now)
            throw new ConflictException("The upload expired; request a new one.");

        var stored = await storage.HeadAsync(version.StorageKey, ct)
            ?? throw new ConflictException("No content was uploaded for this version.");
        var isSizeValid = stored.Size > 0 && stored.Size <= settings.MaxUploadBytes;
        if (!isSizeValid)
            await RejectAsync(version, ct);

        version.Commit(stored.Size);
        file.Activate(
            request.VersionNo,
            stored.Size,
            version.ContentType);
        auditor.Record(
            "file.uploaded",
            "file",
            request.FileId,
            $"v{request.VersionNo}, {stored.Size} bytes");
        await store.SaveAsync(ct);

        return file;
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
}
