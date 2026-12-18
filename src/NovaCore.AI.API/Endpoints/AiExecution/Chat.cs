using NovaCore.AI.API.Security;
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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/internal/ai/chat",
                async (
                    [FromBody] ChatRequest request,
                    [FromServices] IAiExecutionService execution,
                    [FromServices] ICurrentUserService user,
                    CancellationToken ct = default) =>
                {
                    PermissionGuard.Ensure(user, AiPermissions.Execution.Execute);

                    var chat = new AiChatRequest(
                        request.Application,
                        request.Feature,
                        request.Messages,
                        request.Tier,
                        request.Required ?? ModelCapabilities.Chat,
                        request.MaxOutputTokens,
                        request.Temperature,
                        request.UseContext ?? false);
                    var result = await execution.ChatAsync(chat, ct);
                    return ApiResponse<AiChatResult>.Ok(result);
                })
            .WithTags("AI Execution")
            .RequireAuthorization()
            .WithSummary("AI_Chat")
            .WithDisplayName("Chat API")
            .Produces<ApiResponse<AiChatResult>>();
    }
}
