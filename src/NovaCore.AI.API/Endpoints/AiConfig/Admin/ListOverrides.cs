using NovaCore.AI.Application.Models.Configuration;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class ListOverridesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/ai-config/overrides",
                async (
                    [FromServices] TenantModelConfigService service,
                    CancellationToken ct = default) =>
                {
                    var items = await service.ListOverridesAsync(ct);
                    var dtos = items.Select(FunctionOverrideDto.From).ToArray();
                    return ApiResponse<FunctionOverrideDto[]>.Ok(dtos);
                })
            .WithTags("AiConfig (Admin)")
            .RequirePermissions(AiPermissions.Config.View)
            .WithSummary("AI_ListOverrides")
            .WithDisplayName("List Overrides API")
            .Produces<ApiResponse<FunctionOverrideDto[]>>();
    }
}
