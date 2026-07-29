
using Microsoft.Extensions.Logging;
using PDFtoImage;
using SkiaSharp;
using System.Diagnostics;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Extractors;

/// <summary>
/// Extracts text from PDFs. The text layer is read via Poppler's pdftotext
/// (NOT PdfPig — PdfPig does not correctly reorder/shape Arabic/RTL text,
/// while pdftotext -layout does, matching the previous working implementation).
/// Pages with little/no extractable text (i.e. scanned pages) are rendered
/// to an image and OCR'd automatically. A failure on a single page (corrupt
/// page, render error, etc.) is logged and skipped rather than aborting the
/// whole document — important for large multi-hundred-page files.
/// </summary>
public sealed class PdfTextExtractor : ITextExtractor
{
    private const int MinCharsToSkipOcr = 10;
    private const int RenderDpi = 300;

    private readonly IOcrEngine _ocrEngine;
    private readonly ILogger<PdfTextExtractor> _logger;

    public PdfTextExtractor(IOcrEngine ocrEngine, ILogger<PdfTextExtractor> logger)
    {
        _ocrEngine = ocrEngine;
        _logger = logger;
    }

    public bool CanHandle(string extension) => extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);

    public async Task<ExtractedDocumentResult> ExtractAsync(
        Stream fileStream,
        string fileName)
    {
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        var pdfBytes = ms.ToArray();

        var actualPageCount = GetPageCount(pdfBytes);
        var pageTexts = await ExtractTextLayerPerPageAsync(pdfBytes);
        pageTexts = ReconcilePageCount(pageTexts, actualPageCount);

        var pages = new List<PageContent>();
        var ocrConfidences = new List<float>();
        var usedOcr = false;

        for (var i = 0; i < pageTexts.Count; i++)
        {
            var pageNumber = i + 1;
            var text = pageTexts[i].Trim();

            if (text.Length >= MinCharsToSkipOcr)
            {
                pages.Add(new PageContent { PageNumber = pageNumber, Text = text });
                continue;
            }

            // Sparse/empty text layer -> treat as a scanned page and OCR it.
            // Guard the index defensively even after reconciliation, and never
            // let a single bad page take down the whole document.
            if (i >= actualPageCount)
            {
                _logger.LogWarning(
                    "Skipping page {PageNumber}: computed index {Index} is outside the PDF's actual page range (0-{MaxIndex}).",
                    pageNumber, i, actualPageCount - 1);
                pages.Add(new PageContent { PageNumber = pageNumber, Text = string.Empty });
                continue;
            }

            try
            {
                var ocrResult = await OcrPageAsync(pdfBytes, i);
                usedOcr = true;
                ocrConfidences.Add(ocrResult.MeanConfidence);

                pages.Add(new PageContent
                {
                    PageNumber = pageNumber,
                    Text = ocrResult.Text,
                    OcrConfidence = ocrResult.MeanConfidence
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OCR failed for page {PageNumber} (index {Index}); skipping this page.", pageNumber, i);
                pages.Add(new PageContent { PageNumber = pageNumber, Text = string.Empty });
            }
        }

        return new ExtractedDocumentResult
        {
            PagesCount = pages.Count,
            Pages = pages,
            Text = string.Join(Environment.NewLine, pages.Select(p => p.Text)),
            UsedOcr = usedOcr,
            OcrConfidence = ocrConfidences.Count > 0 ? ocrConfidences.Average() : null
        };
    }

    private static int GetPageCount(byte[] pdfBytes)
    {
        using var stream = new MemoryStream(pdfBytes);
        return Conversion.GetPageCount(stream);
    }

    /// <summary>
    /// pdftotext's page-split count doesn't always exactly match the PDF's
    /// real page count (e.g. some Poppler builds emit a trailing form-feed
    /// after the last page, adding one extra empty split). This aligns the
    /// two so page indices passed to OcrPageAsync are always valid.
    /// </summary>
    private List<string> ReconcilePageCount(List<string> pageTexts, int actualPageCount)
    {
        if (pageTexts.Count == actualPageCount)
            return pageTexts;

        if (pageTexts.Count > actualPageCount)
        {
            _logger.LogWarning(
                "pdftotext produced {SplitCount} page splits but the PDF has {ActualCount} pages; trimming extra trailing split(s).",
                pageTexts.Count, actualPageCount);
            return pageTexts.Take(actualPageCount).ToList();
        }

        _logger.LogWarning(
            "pdftotext produced {SplitCount} page splits but the PDF has {ActualCount} pages; padding missing page(s) so they fall back to OCR.",
            pageTexts.Count, actualPageCount);
        var padded = new List<string>(pageTexts);
        padded.AddRange(Enumerable.Repeat(string.Empty, actualPageCount - pageTexts.Count));
        return padded;
    }

    /// <summary>
    /// Runs pdftotext once for the whole file and splits the result into
    /// per-page text. Poppler inserts a form-feed character (\f) between
    /// pages by default, so a single process call gives us per-page text
    /// without needing PdfPig or repeated process invocations.
    /// </summary>
    private static async Task<List<string>> ExtractTextLayerPerPageAsync(byte[] pdfBytes)
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.pdf");
        await File.WriteAllBytesAsync(tempFile, pdfBytes);

        try
        {
            var exePath = Path.Combine(
                AppContext.BaseDirectory, "Tools", "Poppler", "Library", "bin", "pdftotext.exe");

            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = $"-enc UTF-8 -layout \"{tempFile}\" -",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            using var process = Process.Start(psi)
                ?? throw new InvalidOperationException("Failed to start pdftotext process.");

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
                throw new InvalidOperationException($"pdftotext failed: {error}");

            return output.Split('\f').ToList();
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    private async Task<OcrResult> OcrPageAsync(byte[] pdfBytes, int pageIndex)
    {
        using var renderStream = new MemoryStream(pdfBytes);
        using var bitmap = Conversion.ToImage(
            renderStream,
            page: pageIndex,
            options: new RenderOptions(Dpi: RenderDpi));

        using var skImage = SKImage.FromBitmap(bitmap);
        using var encoded = skImage.Encode(SKEncodedImageFormat.Png, 100);

        return await _ocrEngine.RecognizeAsync(encoded.ToArray());
    }
}