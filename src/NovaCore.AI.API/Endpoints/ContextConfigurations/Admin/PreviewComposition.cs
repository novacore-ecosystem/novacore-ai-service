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
    private readonly string[] API_DESC = [
        "# Preview Composition API",
        "",
        "## User story",
        "As a context manager, I see the exact context an application feature would receive.",
        "",
        "## Notes",
        "- Uses the same composer and cache as real calls.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/context/compose-preview", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ComposedContext?>>();
    }
}
