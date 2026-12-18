namespace NovaCore.AI.Infrastructure.Models.Configuration;

public sealed class CredentialEncryptionOptions
{
    /// <summary>Configuration section name</summary>
    public const string Section = "AiCredentials";

    /// <summary>Base64 256-bit key that encrypts tenant provider keys</summary>
    public string EncryptionKey { get; set; } = string.Empty;

    /// <summary>
    /// Whether the key is a valid base64 256-bit value
    /// </summary>
    /// <param name="options">Options</param>
    /// <returns>True when usable</returns>
    public static bool IsValid(CredentialEncryptionOptions options)
    {
        var isBase64 = Convert.TryFromBase64String(
            options.EncryptionKey,
            new byte[64],
            out var length);

        return isBase64 && length == 32;
    }
}
