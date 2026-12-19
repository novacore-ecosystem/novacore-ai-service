namespace NovaCore.AI.Application.Abstractions.Models;

public interface IAiProvider
{
    /// <summary>Provider key as written in the catalog</summary>
    string Key { get; }

    /// <summary>
    /// Runs a chat completion
    /// </summary>
    /// <param name="request">Provider request</param>
    /// <param name="access">Key and endpoint to use</param>
    /// <returns>The completion</returns>
    Task<AiProviderResponse> ChatAsync(
        AiProviderRequest request,
        ProviderAccess access,
        CancellationToken ct = default);
}

public sealed record ProviderAccess(
    string ApiKey,
    string? BaseUrl);

public sealed record AiMessage(
    string Role,
    string Content);

public sealed record AiProviderRequest(
    string Model,
    IReadOnlyList<AiMessage> Messages,
    int? MaxOutputTokens,
    double? Temperature);

public sealed record AiProviderResponse(
    string Content,
    int InputTokens,
    int OutputTokens);
