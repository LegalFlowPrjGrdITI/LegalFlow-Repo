using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;

public interface IFileStorageService
{
    Task<StoredFileResult> SaveAsync(
        Stream stream,
        string originalFileName,
        string contentType);

    Task<Stream> OpenReadAsync(string filePath);

    Task DeleteAsync(string filePath);

    Task<bool> ExistsAsync(string filePath);
}