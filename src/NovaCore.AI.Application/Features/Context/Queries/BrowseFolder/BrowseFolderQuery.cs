using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.BrowseFolder;

public sealed record BrowseFolderQuery(Guid? FolderId) : IQuery<BrowseDto>;
