namespace NovaCore.AI.Infrastructure.Storage;

public sealed class StorageOptions
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Storage";

    /// <summary>Whether object storage is used; off means every storage call fails with a clear message</summary>
    public bool Enabled { get; set; }
    /// <summary>Address the service uses to reach the storage</summary>
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Address clients reach the storage on, when it differs from the internal one</summary>
    public string? PublicEndpoint { get; set; }
    /// <summary>Access key of the service account</summary>
    public string AccessKey { get; set; } = string.Empty;
    /// <summary>Secret key of the service account</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Bucket holding every tenant namespace</summary>
    public string Bucket { get; set; } = "nova-ai";
    /// <summary>Signing region</summary>
    public string Region { get; set; } = "us-east-1";

    /// <summary>
    /// Whether an enabled configuration is complete
    /// </summary>
    /// <param name="options">Options</param>
    /// <returns>True when complete or disabled</returns>
    public static bool IsComplete(StorageOptions options)
        => !options.Enabled
            || (Uri.IsWellFormedUriString(options.Endpoint, UriKind.Absolute)
                && !string.IsNullOrWhiteSpace(options.AccessKey)
                && !string.IsNullOrWhiteSpace(options.SecretKey)
                && !string.IsNullOrWhiteSpace(options.Bucket));
}
