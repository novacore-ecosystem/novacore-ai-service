namespace NovaCore.AI.Application.Abstractions.Models;

public interface IAiExecutionService
{
    /// <summary>
    /// Resolves a model and runs a chat completion; a failure is returned, never retried on another model
    /// </summary>
    /// <param name="request">Chat request</param>
    /// <returns>The completion with the model that produced it</returns>
    Task<AiChatResult> ChatAsync(
        AiChatRequest request,
        CancellationToken ct = default);
}

public sealed record AiChatRequest(
    string Application,
    string Feature,
    IReadOnlyList<AiMessage> Messages,
    ModelTier? Tier = null,
    ModelCapabilities Required = ModelCapabilities.Chat,
    int? MaxOutputTokens = null,
    double? Temperature = null,
    bool UseContext = false);

public sealed record AiChatResult(
    string Content,
    int InputTokens,
    int OutputTokens,
    ResolvedModel Model,
    ContextUsage? Context);

public sealed record ContextUsage(
    int Tokens,
    bool Truncated,
    bool FromCache,
    int Files);
