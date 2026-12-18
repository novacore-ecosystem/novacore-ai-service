using NovaCore.AI.Application.Models.Catalog;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed class ListModelsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/ai-models",
                async (
                    [FromQuery] bool? enabledOnly,
                    [FromServices] ModelCatalogService service,
                    CancellationToken ct = default) =>
                {
                    var models = await service.ListAsync(enabledOnly ?? false, ct);
                    var items = models.Select(ModelDto.From).ToArray();
                    return ApiResponse<ModelDto[]>.Ok(items);
                })
            .WithTags("AiModels (Admin)")
            .RequirePermissions(AiPermissions.Model.View)
            .WithSummary("AI_ListModels")
            .WithDisplayName("List Models API")
            .Produces<ApiResponse<ModelDto[]>>();
    }
}
