using ExtractedDocumentResult = LegalFlow.Infrastructure.AI.Results.ExtractedDocumentResult;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Extractors;

/// <summary>Handles plain image uploads (jpg, png, tiff, bmp...) via OCR.</summary>
public sealed class ImageOcrTextExtractor : ITextExtractor
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".bmp", ".tif", ".tiff", ".webp"
    };

    private readonly IOcrEngine _ocrEngine;

    public ImageOcrTextExtractor(IOcrEngine ocrEngine) => _ocrEngine = ocrEngine;

    public bool CanHandle(string extension) => SupportedExtensions.Contains(extension);

    public async Task<ExtractedDocumentResult> ExtractAsync(Stream fileStream, string fileName)
    {
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);

        var result = await _ocrEngine.RecognizeAsync(ms.ToArray());

        return new ExtractedDocumentResult
        {
            PagesCount = 1,
            Pages = null,
            Text = result.Text,
            UsedOcr = true,
            OcrConfidence = result.MeanConfidence
        };
    }
}
