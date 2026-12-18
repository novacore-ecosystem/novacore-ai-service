namespace NovaCore.AI.API.Security;

public sealed class JwtSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Jwt";

    /// <summary>Key tokens are signed with</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Who issues the tokens</summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>Who the tokens are for</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Whether the signing settings are complete
    /// </summary>
    /// <param name="settings">JWT settings</param>
    /// <returns>True when complete</returns>
    public static bool IsComplete(JwtSettings settings)
        => settings.SecretKey.Length >= 32
            && !string.IsNullOrWhiteSpace(settings.Issuer)
            && !string.IsNullOrWhiteSpace(settings.Audience);
}
