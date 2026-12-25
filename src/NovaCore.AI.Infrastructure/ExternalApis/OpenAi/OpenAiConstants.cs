namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi;

public static class OpenAiConstants
{
    /// <summary>Key of the provider in the model catalog</summary>
    public const string ProviderKey = "openai";
    /// <summary>Address used when a tenant sets none</summary>
    public const string DefaultBaseUrl = "https://api.openai.com/v1";
    /// <summary>Name of the HTTP client</summary>
    public const string ClientName = "openai";
}
