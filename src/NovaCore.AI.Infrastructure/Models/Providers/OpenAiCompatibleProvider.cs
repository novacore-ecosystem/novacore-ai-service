using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NovaCore.AI.Infrastructure.Models.Providers;

/// <summary>
/// Chat completions over the OpenAI wire format, also served by many compatible vendors
/// </summary>
/// <remarks>
/// The key is sent only in the Authorization header and is never logged.
/// </remarks>
public sealed class OpenAiCompatibleProvider(HttpClient http) : IAiProvider
{
    public const string ProviderKey = "openai";
    private const string _defaultBaseUrl = "https://api.openai.com/v1";

    public string Key => ProviderKey;

    public async Task<AiProviderResponse> ChatAsync(
        AiProviderRequest request,
        ProviderAccess access,
        CancellationToken ct = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(access.BaseUrl)
            ? _defaultBaseUrl
            : access.BaseUrl.TrimEnd('/');
        var body = new ChatBody(
            request.Model,
            [.. request.Messages.Select(x => new ChatMessage(x.Role, x.Content))],
            request.MaxOutputTokens,
            request.Temperature);

        using var message = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
        {
            Content = JsonContent.Create(body),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", access.ApiKey);

        using var response = await http.SendAsync(message, ct);
        if (!response.IsSuccessStatusCode)
            throw new BadRequestException($"Provider '{ProviderKey}' answered {(int)response.StatusCode}.");

        var result = await response.Content.ReadFromJsonAsync<ChatResult>(ct)
            ?? throw new BadRequestException($"Provider '{ProviderKey}' returned an empty body.");
        var content = result.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;

        return new AiProviderResponse(
            content,
            result.Usage?.PromptTokens ?? 0,
            result.Usage?.CompletionTokens ?? 0);
    }

    private sealed record ChatMessage(
        string Role,
        string Content);

    private sealed record ChatBody(
        string Model,
        List<ChatMessage> Messages,
        [property: JsonPropertyName("max_tokens"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? MaxTokens,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? Temperature);

    private sealed record ChatChoice(ChatMessage? Message);

    private sealed record ChatUsage(
        [property: JsonPropertyName("prompt_tokens")] int PromptTokens,
        [property: JsonPropertyName("completion_tokens")] int CompletionTokens);

    private sealed record ChatResult(
        List<ChatChoice>? Choices,
        ChatUsage? Usage);
}
