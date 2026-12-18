namespace NovaCore.AI.Application.Context;

public sealed class ContextSettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "Storage:Context";

    /// <summary>Largest accepted upload in bytes</summary>
    public long MaxUploadBytes { get; set; } = 25 * 1024 * 1024;
    /// <summary>How long signed URLs work</summary>
    public TimeSpan UrlLifetime { get; set; } = TimeSpan.FromMinutes(10);
    /// <summary>How long an unconfirmed upload is kept before it is given up</summary>
    public TimeSpan PendingTtl { get; set; } = TimeSpan.FromHours(1);
    /// <summary>How long deleted files keep their content before purge</summary>
    public TimeSpan DeletedRetention { get; set; } = TimeSpan.FromDays(7);
    /// <summary>Media types accepted for upload; an entry ending with /* covers a family</summary>
    public string[] AllowedContentTypes { get; set; } =
    [
        "text/*",
        "application/json",
        "application/pdf",
        "application/xml",
    ];

    /// <summary>
    /// Whether a media type may be uploaded
    /// </summary>
    /// <param name="contentType">Media type</param>
    /// <returns>True when allowed</returns>
    public bool Allows(string contentType)
    {
        var type = contentType.Split(';')[0].Trim().ToLowerInvariant();

        return AllowedContentTypes.Any(x => x.EndsWith("/*", StringComparison.Ordinal)
            ? type.StartsWith(x[..^1], StringComparison.Ordinal)
            : type == x);
    }
}
