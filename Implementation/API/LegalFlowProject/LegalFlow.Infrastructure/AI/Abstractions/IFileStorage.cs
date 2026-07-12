using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IFileStorage
{
    Task<StoredFileResult> SaveAsync(
        Stream stream, string originalFileName, string contentType, string userId,
    string role, string category);

    Task<Stream> OpenReadAsync(string filePath);

    Task DeleteAsync(string filePath);

    Task<bool> ExistsAsync(string filePath);
}