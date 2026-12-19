namespace NovaCore.AI.Infrastructure.Models.Configuration;

public sealed class AiPlatformOptions
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Ai:Platform";

    /// <summary>Platform keys by provider key</summary>
    public Dictionary<string, PlatformProviderOptions> Providers { get; set; } = [];
    /// <summary>Whether the deterministic mock provider is available, for tests and local runs</summary>
    public bool MockProviderEnabled { get; set; }
}

public sealed class PlatformProviderOptions
{
    /// <summary>Secret key of the platform account</summary>
    public string ApiKey { get; set; } = string.Empty;
    /// <summary>Own endpoint, empty for the provider default</summary>
    public string? BaseUrl { get; set; }
}
