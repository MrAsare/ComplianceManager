namespace ComplianceManager.Api.Tests;

internal sealed class FakeFileStorageService : IFileStorageService
{
    public Task UploadAsync(string key, Stream fileStream, string contentType) =>
        Task.CompletedTask;

    public Task DeleteAsync(string key) => Task.CompletedTask;

    public string GenerateAccessURL(string key) => "FAKE URL";

    public Task DeleteAsync(List<string> key) => Task.CompletedTask;
}
