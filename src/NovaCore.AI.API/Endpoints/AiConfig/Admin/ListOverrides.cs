using NovaCore.AI.Application.Features.Models.DTOs;
using NovaCore.AI.Application.Features.Models.Queries.ListOverrides;

namespace NovaCore.AI.API.Endpoints.AiConfig.Admin;

public sealed class ListOverridesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Overrides API",
        "",
        "## User story",
        "As a tenant admin, I list the models fixed for specific features.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/ai-config/overrides", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListOverridesQuery();
            var items = await sender.Send(query, ct);
            var dtos = items.Select(FunctionOverrideDto.From).ToArray();
            return ApiResponse<FunctionOverrideDto[]>.Ok(dtos);
        })
        .WithTags("AiConfig (Admin)")
        .RequirePermissions(AiPermissions.Config.View)
        .WithSummary("AI_ListOverrides")
        .WithDisplayName("List Overrides API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<FunctionOverrideDto[]>>();
    }
}
