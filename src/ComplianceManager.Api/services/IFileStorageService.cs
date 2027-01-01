public interface IFileStorageService
{
    Task UploadAsync(
        string s3Key,
        Stream fileStream,
        string contentType
    );

    Task DeleteAsync(string s3Key);

    Task DeleteAsync(List<string> s3Key);

    string GenerateAccessURL(string s3Key);
}
