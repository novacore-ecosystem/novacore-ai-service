using NovaCore.AI.API.Security;
using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Features.Composition.Queries.ComposeContext;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.AI.API.Endpoints.AiExecution;

public sealed record ComposeContextRequest(
    string Application,
    string Feature,
    int? MaxTokens);

public sealed class ComposeContextEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Compose Context API",
        "",
        "## User story",
        "As a backend service, I get the ready context text of an application feature to use in my own prompt.",
        "",
        "## Notes",
        "- Internal endpoint; needs `ai-service:executions:execute`.",
        "- Returns null data when no configuration is assigned to the application and feature. A `*` assignment matches any feature.",
        "- `fromCache` tells whether the composed text came from cache; any file or configuration change produces a fresh result.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/internal/ai/context/compose", async (
            [FromBody] ComposeContextRequest request,
            [FromServices] ISender sender,
            [FromServices] ICurrentUserService user,
            CancellationToken ct = default) =>
        {
            PermissionGuard.Ensure(user, AiPermissions.Context.View);

            var query = new ComposeContextQuery(
                request.Application,
                request.Feature,
                request.MaxTokens);
            var composed = await sender.Send(query, ct);
            return ApiResponse<ComposedContext?>.Ok(composed);
        })
        .WithTags("AI Execution")
        .RequireAuthorization()
        .WithSummary("AI_ComposeContext")
        .WithDisplayName("Compose Context API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ComposedContext?>>();
    }
}
