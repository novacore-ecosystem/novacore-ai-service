using NovaCore.AI.Application.Models.Catalog;
using NovaCore.AI.Application.Models.Dtos;

namespace NovaCore.AI.API.Endpoints.AiModels.Admin;

public sealed record UpsertModelRequest(
    string Provider,
    string Model,
    string DisplayName,
    ModelTier Tier,
    ModelCapabilities Capabilities,
    int ContextWindow,
    int MaxOutputTokens,
    decimal InputPricePerMillion,
    decimal OutputPricePerMillion,
    bool Enabled);

public sealed class UpsertModelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Upsert Model API",
        "",
        "## User story",
        "As a platform admin, I add or change a model of the catalog.",
        "",
        "## Notes",
        "- The id is `provider/model`. Prices are per million tokens.",
        "",
        "## Values",
        "- `tier`: `Economy` | `Standard` | `Advanced` | `Premium`",
        "- `capabilities`: comma separated flags, e.g. `Chat, JsonOutput`. Flags: `Chat` | `Vision` | `ToolUse` | `JsonOutput` | `Streaming` | `Embeddings`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/ai-models", async (
            [FromBody] UpsertModelRequest request,
            [FromServices] ModelCatalogService service,
            CancellationToken ct = default) =>
        {
            var model = new ModelDefinition
            {
                Id = ModelDefinition.BuildId(request.Provider, request.Model),
                Provider = request.Provider.Trim().ToLowerInvariant(),
                Model = request.Model.Trim(),
                DisplayName = request.DisplayName,
                Tier = request.Tier,
                Capabilities = request.Capabilities,
                ContextWindow = request.ContextWindow,
                MaxOutputTokens = request.MaxOutputTokens,
                InputPricePerMillion = request.InputPricePerMillion,
                OutputPricePerMillion = request.OutputPricePerMillion,
                Enabled = request.Enabled,
            };
            await service.UpsertAsync(model, ct);
            return ApiResponse<ModelDto>.Ok(ModelDto.From(model));
        })
        .WithTags("AiModels (Admin)")
        .RequirePermissions(AiPermissions.Model.Manage)
        .WithSummary("AI_UpsertModel")
        .WithDisplayName("Upsert Model API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ModelDto>>();
    }
}
