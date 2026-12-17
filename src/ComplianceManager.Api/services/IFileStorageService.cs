public interface IFileStorageService
{
    Task UploadAsync(
        string key,
        Stream fileStream,
        string contentType
    );

    Task DeleteAsync(string key);

    string GenerateAccessURL(string key);
}
