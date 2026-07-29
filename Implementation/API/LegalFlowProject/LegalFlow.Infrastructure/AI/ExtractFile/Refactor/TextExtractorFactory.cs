using Microsoft.AspNetCore.Http;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Extractors;

public sealed class TextExtractorFactory : ITextExtractorFactory
{
    private readonly IEnumerable<ITextExtractor> _extractors;

    public TextExtractorFactory(IEnumerable<ITextExtractor> extractors) => _extractors = extractors;

    public ITextExtractor Resolve(string extension)
    {
        var extractor = _extractors.FirstOrDefault(e => e.CanHandle(extension));
        if (extractor is null)
            throw new NotSupportedException($"No text extractor registered for file extension '{extension}'.");

        return extractor;
    }
}

/// <summary>Convenience entry point for controllers: pass an IFormFile, get extracted text back.</summary>
public sealed class DocumentTextExtractionService
{
    private readonly ITextExtractorFactory _factory;

    public DocumentTextExtractionService(ITextExtractorFactory factory) => _factory = factory;

    public async Task<ExtractedDocumentResult> ExtractAsync(IFormFile file)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("No file was provided.", nameof(file));

        var extension = Path.GetExtension(file.FileName);
        var extractor = _factory.Resolve(extension);

        await using var stream = file.OpenReadStream();
        return await extractor.ExtractAsync(stream, file.FileName);
    }
}
