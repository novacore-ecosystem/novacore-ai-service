using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.AI.Application.Features.Models.Queries.ListModels;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed class ListModelsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Models API",
        "",
        "## User story",
        "As a platform admin, I see the model catalog.",
        "",
        "## Notes",
        "- Send `enabledOnly=true` to hide disabled models.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/ai-models", async (
            [FromQuery] bool? enabledOnly,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListModelsQuery(enabledOnly ?? false);
            var models = await sender.Send(query, ct);
            var items = models.Select(ModelDto.From).ToArray();
            return ApiResponse<ModelDto[]>.Ok(items);
        })
        .WithTags("AiModels (Admin)")
        .RequirePermissions(AiPermissions.Model.View)
        .WithSummary("AI_ListModels")
        .WithDisplayName("List Models API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ModelDto[]>>();
    }
}
