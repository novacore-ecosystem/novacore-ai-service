namespace NovaCore.AI.Application.Abstractions.Context;

public interface IObjectStorage
{
    /// <summary>
    /// Reads size and type of an object
    /// </summary>
    /// <param name="key">Object key</param>
    /// <returns>The info, or null when the object is missing</returns>
    Task<StoredObjectInfo?> HeadAsync(
        string key,
        CancellationToken ct = default);

    /// <summary>
    /// Writes content from the server side
    /// </summary>
    /// <param name="key">Object key</param>
    /// <param name="content">Content</param>
    /// <param name="contentType">Media type</param>
    Task PutAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken ct = default);

    /// <summary>
    /// Opens content for reading
    /// </summary>
    /// <param name="key">Object key</param>
    /// <returns>A readable stream</returns>
    Task<Stream> OpenReadAsync(
        string key,
        CancellationToken ct = default);

    /// <summary>
    /// Copies an object inside storage
    /// </summary>
    /// <param name="sourceKey">Source key</param>
    /// <param name="targetKey">Target key</param>
    Task CopyAsync(
        string sourceKey,
        string targetKey,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes an object; a missing object is not an error
    /// </summary>
    /// <param name="key">Object key</param>
    Task DeleteAsync(
        string key,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a short-lived URL a client can upload to
    /// </summary>
    /// <param name="key">Object key</param>
    /// <param name="contentType">Media type the upload must use</param>
    /// <param name="lifetime">How long the URL works</param>
    /// <returns>The signed URL</returns>
    Task<SignedUrl> CreateUploadUrlAsync(
        string key,
        string contentType,
        TimeSpan lifetime,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a short-lived URL a client can download from
    /// </summary>
    /// <param name="key">Object key</param>
    /// <param name="fileName">Name offered to the browser</param>
    /// <param name="lifetime">How long the URL works</param>
    /// <returns>The signed URL</returns>
    Task<SignedUrl> CreateDownloadUrlAsync(
        string key,
        string fileName,
        TimeSpan lifetime,
        CancellationToken ct = default);
}

public sealed record StoredObjectInfo(
    long Size,
    string ContentType);

public sealed record SignedUrl(
    string Url,
    DateTime ExpiresAt,
    Dictionary<string, string> Headers);
