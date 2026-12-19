using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Queries.ComposeContext;

public sealed class ComposeContextHandler(
    IContextComposer composer) : IQueryHandler<ComposeContextQuery, ComposedContext?>
{
    public async Task<ComposedContext?> Handle(
        ComposeContextQuery request,
        CancellationToken ct = default)
    {
        return await composer.ComposeAsync(
            request.Application,
            request.Feature,
            request.MaxTokens,
            ct);
    }
}
