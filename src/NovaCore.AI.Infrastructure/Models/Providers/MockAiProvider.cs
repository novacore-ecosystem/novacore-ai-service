namespace NovaCore.AI.Infrastructure.Models.Providers;

/// <summary>
/// Deterministic provider for tests and local runs; echoes the last message
/// </summary>
public sealed class MockAiProvider : IAiProvider
{
    public string Key => PlatformCredentials.MockKey;

    public Task<AiProviderResponse> ChatAsync(
        AiProviderRequest request,
        ProviderAccess access,
        CancellationToken ct = default)
    {
        var last = request.Messages[^1].Content;
        var input = request.Messages.Sum(x => x.Content.Length) / 4;
        var content = $"[{request.Model}] {last}";

        return Task.FromResult(new AiProviderResponse(
            content,
            input,
            content.Length / 4));
    }
}
