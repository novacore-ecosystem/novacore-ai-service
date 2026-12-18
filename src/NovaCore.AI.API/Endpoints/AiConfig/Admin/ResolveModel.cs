namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed record ResolveModelRequest(
    string Application,
    string Feature,
    ModelCapabilities? Required,
    ModelTier? Tier);

public sealed class ResolveModelEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/ai-config/resolve",
                async (
                    [FromBody] ResolveModelRequest request,
                    [FromServices] IModelResolver resolver,
                    CancellationToken ct = default) =>
                {
                    var modelRequest = new ModelRequest(
                        request.Application,
                        request.Feature,
                        request.Required ?? ModelCapabilities.Chat,
                        request.Tier);
                    var resolved = await resolver.ResolveAsync(modelRequest, ct);
                    return ApiResponse<ResolvedModel>.Ok(resolved);
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.View)
            .WithSummary("AI_ResolveModel")
            .WithDisplayName("Resolve Model API")
            .Produces<ApiResponse<ResolvedModel>>();
    }
}
