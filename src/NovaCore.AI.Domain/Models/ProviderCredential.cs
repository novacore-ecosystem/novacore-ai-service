namespace NovaCore.AI.Domain.Models;

/// <summary>
/// A tenant owned provider key, kept encrypted
/// </summary>
public sealed class ProviderCredential : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Provider key</summary>
    public string Provider { get; private set; } = string.Empty;
    /// <summary>Encrypted secret; never leaves the service</summary>
    public string EncryptedSecret { get; private set; } = string.Empty;
    /// <summary>Last characters of the secret, for recognition</summary>
    public string Hint { get; private set; } = string.Empty;
    /// <summary>Own endpoint of the provider, null for the default</summary>
    public string? BaseUrl { get; private set; }
    /// <summary>Whether the key can be used</summary>
    public bool IsActive { get; private set; }

    private ProviderCredential()
    {
    }

    /// <summary>
    /// Creates an active credential
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <param name="encryptedSecret">Encrypted secret</param>
    /// <param name="hint">Recognition hint</param>
    /// <param name="baseUrl">Own endpoint</param>
    /// <returns>The credential</returns>
    public static ProviderCredential Create(
        string provider,
        string encryptedSecret,
        string hint,
        string? baseUrl)
    {
        var credential = new ProviderCredential
        {
            Id = Guid.CreateVersion7(),
            Provider = Slugs.Key(provider, "Provider"),
        };
        credential.Replace(
            encryptedSecret,
            hint,
            baseUrl);

        return credential;
    }

    /// <summary>
    /// Replaces the secret and activates the credential
    /// </summary>
    /// <param name="encryptedSecret">Encrypted secret</param>
    /// <param name="hint">Recognition hint</param>
    /// <param name="baseUrl">Own endpoint</param>
    public void Replace(
        string encryptedSecret,
        string hint,
        string? baseUrl)
    {
        EncryptedSecret = Guard.Required(
            encryptedSecret,
            4000,
            "Secret");
        Hint = Guard.Optional(
            hint,
            16,
            "Hint");
        BaseUrl = ValidateUrl(baseUrl);
        IsActive = true;
        Touch();
    }

    /// <summary>
    /// Stops the key from being used
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        Touch();
    }

    private static string? ValidateUrl(string? baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl)) return null;

        var isHttp = Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out var uri)
            && uri.Scheme is "https" or "http";
        if (!isHttp)
            throw ExceptionFactory.InvalidState("Base URL must be an absolute http or https address.");

        return baseUrl.Trim().TrimEnd('/');
    }
}
