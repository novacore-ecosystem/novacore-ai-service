using NovaCore.AI.Application.Composition;
using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.API.Endpoints.ContextConfigurations.Admin;

public sealed record ComposeRequest(
    string Application,
    string Feature,
    int? MaxTokens);

public sealed class PreviewCompositionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/context/compose-preview",
                async (
                    [FromBody] ComposeRequest request,
                    [FromServices] IContextComposer composer,
                    CancellationToken ct = default) =>
                {
                    var composed = await composer.ComposeAsync(request.Application, request.Feature, request.MaxTokens, ct);
                    return ApiResponse<ComposedContext?>.Ok(composed);
                })
            .WithTags("ContextConfigurations (Admin)")
            .RequirePermissions(AiPermissions.Context.View)
            .WithSummary("AI_PreviewComposition")
            .WithDisplayName("Preview Composition API")
            .Produces<ApiResponse<ComposedContext?>>();
    }
}
