using System.Text.Json.Serialization;

namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Models;

public sealed record OpenAiMessage(
    string Role,
    string Content);

public sealed record OpenAiChatBody(
    string Model,
    List<OpenAiMessage> Messages,
    [property: JsonPropertyName("max_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? MaxTokens,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? Temperature);

public sealed record OpenAiChoice(OpenAiMessage? Message);

public sealed record OpenAiUsage(
    [property: JsonPropertyName("prompt_tokens")] int PromptTokens,
    [property: JsonPropertyName("completion_tokens")] int CompletionTokens);

public sealed record OpenAiChatResult(
    List<OpenAiChoice>? Choices,
    OpenAiUsage? Usage);
