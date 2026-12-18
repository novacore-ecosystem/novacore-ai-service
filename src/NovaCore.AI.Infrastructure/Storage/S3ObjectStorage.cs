using Amazon.S3;
using Amazon.S3.Model;

namespace NovaCore.AI.Infrastructure.Storage;

/// <summary>
/// Object storage over the S3 protocol, served by MinIO
/// </summary>
/// <remarks>
/// Signed URLs are made with a client bound to the public endpoint; they carry no service credentials.
/// </remarks>
public sealed class S3ObjectStorage : IObjectStorage, IDisposable
{
    private readonly AmazonS3Client _internal;
    private readonly AmazonS3Client _signer;
    private readonly string _bucket;
    private readonly Protocol _protocol;

    public S3ObjectStorage(IOptions<StorageOptions> options)
    {
        var settings = options.Value;
        _bucket = settings.Bucket;
        var signingEndpoint = string.IsNullOrWhiteSpace(settings.PublicEndpoint) ? settings.Endpoint : settings.PublicEndpoint;
        _protocol = signingEndpoint.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? Protocol.HTTP : Protocol.HTTPS;
        _internal = Create(settings, settings.Endpoint);
        _signer = Create(
            settings,
            string.IsNullOrWhiteSpace(settings.PublicEndpoint) ? settings.Endpoint : settings.PublicEndpoint);
    }

    public async Task<StoredObjectInfo?> HeadAsync(
        string key,
        CancellationToken ct = default)
    {
        try
        {
            var response = await _internal.GetObjectMetadataAsync(_bucket, key, ct);

            return new StoredObjectInfo(
                response.ContentLength,
                response.Headers.ContentType);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task PutAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
            UseChunkEncoding = false,
        };
        await _internal.PutObjectAsync(request, ct);
    }

    public async Task<Stream> OpenReadAsync(
        string key,
        CancellationToken ct = default)
    {
        var response = await _internal.GetObjectAsync(_bucket, key, ct);

        return response.ResponseStream;
    }

    public async Task CopyAsync(
        string sourceKey,
        string targetKey,
        CancellationToken ct = default)
        => await _internal.CopyObjectAsync(
            _bucket,
            sourceKey,
            _bucket,
            targetKey,
            ct);

    public async Task DeleteAsync(
        string key,
        CancellationToken ct = default)
        => await _internal.DeleteObjectAsync(_bucket, key, ct);

    public async Task<SignedUrl> CreateUploadUrlAsync(
        string key,
        string contentType,
        TimeSpan lifetime,
        CancellationToken ct = default)
    {
        var expires = DateTime.UtcNow.Add(lifetime);
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucket,
            Key = key,
            Verb = HttpVerb.PUT,
            Expires = expires,
            Protocol = _protocol,
            ContentType = contentType,
        };
        var url = await _signer.GetPreSignedURLAsync(request);

        return new SignedUrl(
            url,
            expires,
            new Dictionary<string, string>
            {
                ["Content-Type"] = contentType,
            });
    }

    public async Task<SignedUrl> CreateDownloadUrlAsync(
        string key,
        string fileName,
        TimeSpan lifetime,
        CancellationToken ct = default)
    {
        var expires = DateTime.UtcNow.Add(lifetime);
        var safeName = new string([.. fileName.Where(c => !char.IsControl(c) && c != '"' && c != '\\')]);
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = expires,
            Protocol = _protocol,
        };
        request.ResponseHeaderOverrides.ContentDisposition = $"attachment; filename=\"{safeName}\"";
        var url = await _signer.GetPreSignedURLAsync(request);

        return new SignedUrl(
            url,
            expires,
            []);
    }

    /// <summary>
    /// Creates the bucket when it is missing
    /// </summary>
    public async Task EnsureBucketAsync(CancellationToken ct = default)
    {
        var buckets = await _internal.ListBucketsAsync(ct);
        var exists = buckets.Buckets.Any(x => x.BucketName == _bucket);
        if (exists) return;

        await _internal.PutBucketAsync(_bucket, ct);
    }

    public void Dispose()
    {
        _internal.Dispose();
        _signer.Dispose();
    }

    private static AmazonS3Client Create(
        StorageOptions settings,
        string endpoint)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            ForcePathStyle = true,
            AuthenticationRegion = settings.Region,
        };

        return new AmazonS3Client(
            settings.AccessKey,
            settings.SecretKey,
            config);
    }
}
