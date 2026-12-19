using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.GetFolderTree;

public sealed record GetFolderTreeQuery() : IQuery<List<FolderNodeDto>>;
