namespace NovaCore.AI.Application.Features.Context.Queries.GetFile;

public sealed record GetFileQuery(Guid Id) : IQuery<ContextFile>;
