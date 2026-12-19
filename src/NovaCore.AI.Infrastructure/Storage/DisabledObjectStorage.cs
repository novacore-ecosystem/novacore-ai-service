namespace NovaCore.AI.Infrastructure.Storage;

/// <summary>
/// Stands in when storage is switched off; every call explains what to enable
/// </summary>
public sealed class DisabledObjectStorage : IObjectStorage
{
    public Task<StoredObjectInfo?> HeadAsync(string key, CancellationToken ct = default) => Fail<StoredObjectInfo?>();
    public Task PutAsync(string key, Stream content, string contentType, CancellationToken ct = default) => Fail();
    public Task<Stream> OpenReadAsync(string key, CancellationToken ct = default) => Fail<Stream>();
    public Task CopyAsync(string sourceKey, string targetKey, CancellationToken ct = default) => Fail();
    public Task DeleteAsync(string key, CancellationToken ct = default) => Fail();
    public Task<SignedUrl> CreateUploadUrlAsync(string key, string contentType, TimeSpan lifetime, CancellationToken ct = default) => Fail<SignedUrl>();
    public Task<SignedUrl> CreateDownloadUrlAsync(string key, string fileName, TimeSpan lifetime, CancellationToken ct = default) => Fail<SignedUrl>();

    private static Task Fail()
        => throw new BadRequestException("Object storage is not enabled; set Storage:Enabled and its endpoint and keys.");

    private static Task<T> Fail<T>()
        => throw new BadRequestException("Object storage is not enabled; set Storage:Enabled and its endpoint and keys.");
}
