using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using DeLaSur.Application.Abstractions.Storage;
using Microsoft.Extensions.Options;

namespace DeLaSur.Infrastructure.Storage;

internal sealed class S3FileStorage : IFileStorage
{
    private readonly AmazonS3Client client;
    private readonly string bucketName;

    public S3FileStorage(IOptions<S3StorageOptions> options)
    {
        S3StorageOptions settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.BucketName))
        {
            throw new InvalidOperationException("Storage:S3:BucketName must be configured.");
        }

        bucketName = settings.BucketName;
        var config = new AmazonS3Config
        {
            ForcePathStyle = settings.ForcePathStyle
        };
        if (!string.IsNullOrWhiteSpace(settings.ServiceUrl))
        {
            config.ServiceURL = settings.ServiceUrl;
            config.AuthenticationRegion = settings.Region;
        }
        else
        {
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(settings.Region);
        }

        client = !string.IsNullOrWhiteSpace(settings.AccessKey) && !string.IsNullOrWhiteSpace(settings.SecretKey)
            ? new AmazonS3Client(new BasicAWSCredentials(settings.AccessKey, settings.SecretKey), config)
            : new AmazonS3Client(config);
    }

    public async Task UploadAsync(
        string key, byte[] data, string contentType, CancellationToken cancellationToken = default)
    {
        using var stream = new MemoryStream(data, writable: false);
        await client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucketName,
            Key = key,
            InputStream = stream,
            ContentType = contentType
        }, cancellationToken);
    }

    public async Task<byte[]> DownloadAsync(string key, CancellationToken cancellationToken = default)
    {
        using GetObjectResponse response = await client.GetObjectAsync(bucketName, key, cancellationToken);
        using var stream = new MemoryStream();
        await response.ResponseStream.CopyToAsync(stream, cancellationToken);
        return stream.ToArray();
    }

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
        client.DeleteObjectAsync(bucketName, key, cancellationToken);
}
