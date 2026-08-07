namespace LegalFlow.Infrastructure.AI.Results;

///////////////////////// 
public sealed class PageContent
{
    public int PageNumber { get; init; }
    public string Text { get; init; } = string.Empty;

    /// <summary>OCR confidence for this page, if the page was recognized via OCR.</summary>
    public float? OcrConfidence { get; init; }
}

public sealed class ExtractedDocumentResult
{
    public int PagesCount { get; init; }
    public List<PageContent>? Pages { get; init; }
    public string Text { get; init; } = string.Empty;

    /// <summary>True if any part of the document required OCR (e.g. scanned pages).</summary>
    public bool UsedOcr { get; init; }

    /// <summary>Average OCR confidence across pages/regions that used OCR, if applicable.</summary>
    public float? OcrConfidence { get; init; }
}
