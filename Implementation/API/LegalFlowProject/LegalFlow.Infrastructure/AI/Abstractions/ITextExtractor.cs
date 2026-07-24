namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ITextExtractor
{
    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
    Task<string> ExtractAsync(string filePath);

    bool CanHandle(string extension);
}