namespace NovaCore.AI.Application.Features.Composition.Queries.ComposeContext;

public sealed record ComposeContextQuery(
    string Application,
    string Feature,
    int? MaxTokens) : IQuery<ComposedContext?>;
