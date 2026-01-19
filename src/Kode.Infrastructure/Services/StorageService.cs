using Amazon.S3;
using Amazon.S3.Model;
using Kode.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Kode.Infrastructure.Services;

public class StorageService : IStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;
    private readonly string _publicUrl;

    public StorageService(IAmazonS3 s3Client, IConfiguration configuration)
    {
        _s3Client = s3Client;
        _bucketName = configuration["CloudflareR2:BucketName"] ?? throw new InvalidOperationException("R2 BucketName not configured");
        _publicUrl = configuration["CloudflareR2:PublicUrl"] ?? throw new InvalidOperationException("R2 PublicUrl not configured");
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var key = $"products/{Guid.NewGuid()}/{fileName}";

        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType,
            DisablePayloadSigning = true // Required for R2
        };

        await _s3Client.PutObjectAsync(request, cancellationToken);

        return GetPublicUrl(key);
    }

    public async Task DeleteAsync(string fileUrl, CancellationToken cancellationToken = default)
    {
        // Extract key from URL
        var key = fileUrl.Replace(_publicUrl + "/", "");

        var request = new DeleteObjectRequest
        {
            BucketName = _bucketName,
            Key = key
        };

        await _s3Client.DeleteObjectAsync(request, cancellationToken);
    }

    public string GetPublicUrl(string key)
    {
        return $"{_publicUrl.TrimEnd('/')}/{key}";
    }
}
