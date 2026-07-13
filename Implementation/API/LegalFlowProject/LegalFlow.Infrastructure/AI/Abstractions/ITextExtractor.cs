using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ITextExtractor
{
    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
    bool CanHandle(string extension);
}