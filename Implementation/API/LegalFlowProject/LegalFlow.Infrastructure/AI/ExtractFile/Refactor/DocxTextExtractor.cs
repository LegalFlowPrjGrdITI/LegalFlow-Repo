using DocumentFormat.OpenXml.Packaging;
using ExtractedDocumentResult = LegalFlow.Infrastructure.AI.Results.ExtractedDocumentResult;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Extractors;


/// <summary>
/// OKay
/// </summary>
public sealed class DocxTextExtractor : ITextExtractor
{
    public bool CanHandle(string extension) => extension.Equals(".docx", StringComparison.OrdinalIgnoreCase);

    public Task<ExtractedDocumentResult> ExtractAsync(Stream fileStream, string fileName)
    {
        using var doc = WordprocessingDocument.Open(fileStream,
            isEditable: false);
        var body = doc.MainDocumentPart?.Document?.Body;

        return Task.FromResult(new ExtractedDocumentResult
        {
            PagesCount = 1,
            Pages = null,
            Text = body?.InnerText ?? string.Empty,
            UsedOcr = false
        });
    }
}
