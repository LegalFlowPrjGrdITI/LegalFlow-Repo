using Microsoft.AspNetCore.Http;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface ITextExtractor
{
    Task<ExtractedDocumentResult> ExtractAsync(Stream stream);
    Task<string> ExtractAsync(string filePath);

    bool CanHandle(string extension);
}

public interface ITextExtractionImageService
{
    Task<OcrResult> ExtractTextAsync(IFormFile image);


}