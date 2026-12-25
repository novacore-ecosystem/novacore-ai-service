using Microsoft.Extensions.Logging;

namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Interceptors;

/// <summary>
/// Logs every request and raw answer of the chat API
/// </summary>
/// <remarks>
/// Headers are never logged, so the key stays out of the logs. Long bodies are cut.
/// </remarks>
public sealed class OpenAiRawLogHandler(ILogger<OpenAiRawLogHandler> logger) : DelegatingHandler
{
    private const int _maxLogged = 4000;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(ct);
        logger.LogInformation("Chat provider request {Method} {Url}. Body: {Body}",
            request.Method,
            request.RequestUri,
            Cut(body));

        var response = await base.SendAsync(request, ct);
        var answer = await response.Content.ReadAsStringAsync(ct);
        logger.LogInformation("Chat provider answer to {Url}. Status: {Status}. Body: {Body}",
            request.RequestUri,
            (int)response.StatusCode,
            Cut(answer));

        return response;
    }

    private static string Cut(string text)
        => text.Length <= _maxLogged ? text : text[.._maxLogged];
}
