using NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Models;

using Refit;

namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Apis;

/// <summary>
/// Chat API of the OpenAI wire format, version 1
/// </summary>
public interface IOpenAiApiV1
{
    [Post("/chat/completions")]
    Task<IApiResponse<OpenAiChatResult>> CreateChatCompletionAsync(
        [Authorize("Bearer")] string apiKey,
        [Body] OpenAiChatBody body,
        CancellationToken ct = default);
}
