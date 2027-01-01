using Amazon.S3;
using Amazon.S3.Model;

public class S3FileStorageService : IFileStorageService
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucketName;

    public S3FileStorageService(
        IAmazonS3 s3,
        IConfiguration configuration)
    {
        _s3 = s3;
        _bucketName = configuration["AWS:BucketName"]!;
    }

    public async Task UploadAsync(
        string key,
        Stream fileStream,
        string contentType)
    {
        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = key,
            InputStream = fileStream,
            ContentType = contentType
        };

        await _s3.PutObjectAsync(request);
    }

    public string GenerateAccessURL(string key)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(5)
        };

        return _s3.GetPreSignedURL(request);
    }

    public async Task DeleteAsync(List<string> keys)
    {
        var request = new DeleteObjectsRequest
        {
            BucketName = _bucketName,
            Objects = keys.Select(key => new KeyVersion { Key = key.ToString() }).ToList()
        };

        await _s3.DeleteObjectsAsync(request);
        // Throws DeleteObjectsException, implement error handling later (Github issue)
    }

    public async Task DeleteAsync(string s3Key)
    {
        await _s3.DeleteObjectAsync(_bucketName, s3Key);
    }
}
