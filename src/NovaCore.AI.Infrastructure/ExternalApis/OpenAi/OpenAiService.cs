using NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Apis;
using NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Models;

using Refit;

namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi;

/// <summary>
/// Chat completions over the OpenAI wire format, also served by many compatible vendors
/// </summary>
/// <remarks>
/// The address differs per tenant, so each call builds its client from the factory.
/// The key is sent only in the Authorization header and is never logged.
/// </remarks>
public sealed class OpenAiService(IHttpClientFactory httpClientFactory) : IOpenAiService
{
    public string Key => OpenAiConstants.ProviderKey;

    public async Task<AiProviderResponse> ChatAsync(
        AiProviderRequest request,
        ProviderAccess access,
        CancellationToken ct = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(access.BaseUrl)
            ? OpenAiConstants.DefaultBaseUrl
            : access.BaseUrl.TrimEnd('/');
        var body = new OpenAiChatBody(
            request.Model,
            [.. request.Messages.Select(x => new OpenAiMessage(x.Role, x.Content))],
            request.MaxOutputTokens,
            request.Temperature);

        var client = httpClientFactory.CreateClient(OpenAiConstants.ClientName);
        client.BaseAddress = new Uri(baseUrl);
        var api = RestService.For<IOpenAiApiV1>(client);

        using var response = await api.CreateChatCompletionAsync(access.ApiKey, body, ct);
        if (!response.IsSuccessStatusCode)
            throw new BadRequestException($"Provider '{Key}' answered {(int)response.StatusCode}.");

        var result = response.Content
            ?? throw new BadRequestException($"Provider '{Key}' returned an empty body.");
        var content = result.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;

        return new AiProviderResponse(
            content,
            result.Usage?.PromptTokens ?? 0,
            result.Usage?.CompletionTokens ?? 0);
    }
}
