using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.IRepository.AI;

public interface ITextExtractor
{
    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
    Task<string> ExtractAsync(string filePath);

    bool CanHandle(string extension);
}