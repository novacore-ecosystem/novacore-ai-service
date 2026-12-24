using NovaCore.AI.API.Security;
using NovaCore.AI.Application.Features.Execution.Commands.Chat;
using NovaCore.AI.Application.Features.Execution.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.AI.API.Endpoints.AiExecution;

public sealed record ChatRequest(
    string Application,
    string Feature,
    List<AiMessage> Messages,
    ModelTier? Tier,
    ModelCapabilities? Required,
    int? MaxOutputTokens,
    double? Temperature,
    bool? UseContext);

public sealed class ChatEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Chat API",
        "",
        "## User story",
        "As a backend service, I send a conversation for a feature and get the model answer without choosing a model myself.",
        "",
        "## Notes",
        "- Internal endpoint; needs `ai-service:executions:execute`.",
        "- The model is resolved as function override, tenant default, platform default. Failures are returned, never retried on another model.",
        "- With `useContext` true the composed context of the application and feature is prepended as a system message and `context` reports files and tokens used.",
        "- `required` defaults to `Chat`.",
        "",
        "## Values",
        "- `tier`: `Economy` | `Standard` | `Advanced` | `Premium` (optional)",
        "- `required`: comma separated flags, e.g. `Chat, JsonOutput`. Flags: `Chat` | `Vision` | `ToolUse` | `JsonOutput` | `Streaming` | `Embeddings`",
        "- `messages[].role`: `system` | `user` | `assistant`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/internal/ai/chat", async (
            [FromBody] ChatRequest request,
            [FromServices] ISender sender,
            [FromServices] ICurrentUserService user,
            CancellationToken ct = default) =>
        {
            PermissionGuard.Ensure(user, AiPermissions.Execution.Execute);

            var chat = new ChatCommand(
                request.Application,
                request.Feature,
                request.Messages,
                request.Tier,
                request.Required ?? ModelCapabilities.Chat,
                request.MaxOutputTokens,
                request.Temperature,
                request.UseContext ?? false);
            var result = await sender.Send(chat, ct);
            return ApiResponse<ChatResult>.Ok(result);
        })
        .WithTags("AI Execution")
        .RequireAuthorization()
        .WithSummary("AI_Chat")
        .WithDisplayName("Chat API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChatResult>>();
    }
}
