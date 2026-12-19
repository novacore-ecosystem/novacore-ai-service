using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.GetFolderTree;

public sealed class GetFolderTreeHandler(
    IContextStore store) : IQueryHandler<GetFolderTreeQuery, List<FolderNodeDto>>
{
    public async Task<List<FolderNodeDto>> Handle(
        GetFolderTreeQuery request,
        CancellationToken ct = default)
    {
        var folders = await store.ListAllFoldersAsync(ct);
        var childrenByParent = folders.ToLookup(x => x.ParentId);

        return BuildNodes(null, childrenByParent);
    }

    private static List<FolderNodeDto> BuildNodes(
        Guid? parentId,
        ILookup<Guid?, ContextFolder> childrenByParent)
        => [.. childrenByParent[parentId]
            .OrderBy(x => x.Name)
            .Select(x => new FolderNodeDto(
                x.Id,
                x.Name,
                BuildNodes(x.Id, childrenByParent)))];
}
