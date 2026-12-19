using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;
using NovaCore.AI.Application.Features.Context.DTOs;

using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.Queries.RequestDownload;

public sealed class RequestDownloadHandler(
    IContextStore store,
    IObjectStorage storage,
    ContextFileLookup files,
    ContextSettings settings) : IQueryHandler<RequestDownloadQuery, DownloadTicketDto>
{
    public async Task<DownloadTicketDto> Handle(
        RequestDownloadQuery request,
        CancellationToken ct = default)
    {
        var file = await files.GetAsync(request.FileId, ct);
        var number = request.VersionNo ?? file.CurrentVersion;
        var version = await store.FindVersionAsync(request.FileId, number, ct);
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
}
