using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Context.Common;

using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.BrowseFolder;

public sealed class BrowseFolderHandler(
    IContextStore store,
    ContextFolderLookup lookup) : IQueryHandler<BrowseFolderQuery, BrowseDto>
{
    public async Task<BrowseDto> Handle(
        BrowseFolderQuery request,
        CancellationToken ct = default)
    {
        ContextFolder? folder = null;
        if (request.FolderId is not null)
            folder = await lookup.GetAsync(request.FolderId.Value, ct);

        var folders = await store.ListFoldersAsync(request.FolderId, ct);
        var files = await store.ListFilesAsync(request.FolderId, ct);
        var breadcrumb = await BuildBreadcrumbAsync(folder, ct);

        return new BrowseDto(
            folder is null ? null : FolderDto.From(folder),
            breadcrumb,
            [.. folders.OrderBy(x => x.Name).Select(FolderDto.From)],
            [.. files.OrderBy(x => x.Name).Select(FileDto.From)]);
    }

    private async Task<List<FolderDto>> BuildBreadcrumbAsync(
        ContextFolder? folder,
        CancellationToken ct)
    {
        var trail = new List<FolderDto>();
        var current = folder;
        while (current is not null)
        {
            trail.Insert(0, FolderDto.From(current));
            current = current.ParentId is null
                ? null
                : await store.FindFolderAsync(current.ParentId.Value, ct);
        }

        return trail;
    }
}
