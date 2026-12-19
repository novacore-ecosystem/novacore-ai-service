using NovaCore.AI.Infrastructure.Models.Configuration;

namespace NovaCore.AI.Infrastructure.Models;

public sealed class PlatformCredentials(IOptionsMonitor<AiPlatformOptions> options) : IPlatformCredentials
{
    public const string MockKey = "mock";

    public ProviderAccess? Find(string provider)
    {
        var current = options.CurrentValue;
        if (provider == MockKey && current.MockProviderEnabled)
            return new ProviderAccess("mock-key", null);

        var found = current.Providers.TryGetValue(provider, out var item);
        var hasKey = found && !string.IsNullOrWhiteSpace(item!.ApiKey);

        return hasKey
            ? new ProviderAccess(item!.ApiKey, item.BaseUrl)
            : null;
    }
}
