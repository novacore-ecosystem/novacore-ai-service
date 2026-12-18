using NovaCore.AI.API.Security;
using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.AI.API.Endpoints.AiExecution;

public sealed record ComposeContextRequest(
    string Application,
    string Feature,
    int? MaxTokens);

public sealed class ComposeContextEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/internal/ai/context/compose",
                async (
                    [FromBody] ComposeContextRequest request,
                    [FromServices] IContextComposer composer,
                    [FromServices] ICurrentUserService user,
                    CancellationToken ct = default) =>
                {
                    PermissionGuard.Ensure(user, AiPermissions.Context.View);

                    var composed = await composer.ComposeAsync(
                        request.Application,
                        request.Feature,
                        request.MaxTokens,
                        ct);
                    return ApiResponse<ComposedContext?>.Ok(composed);
                })
            .WithTags("AI Execution")
            .RequireAuthorization()
            .WithSummary("AI_ComposeContext")
            .WithDisplayName("Compose Context API")
            .Produces<ApiResponse<ComposedContext?>>();
    }
}
