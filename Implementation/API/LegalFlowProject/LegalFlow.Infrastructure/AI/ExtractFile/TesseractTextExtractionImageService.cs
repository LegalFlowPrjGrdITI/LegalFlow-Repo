//using ImageMagick;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Logging;
//using PDFtoImage;
//using SkiaSharp;
//using Tesseract;

//namespace LegalFlow.Infrastructure.AI.ExtractFile;

//public class OcrResult
//{
//    public string Text { get; set; } = string.Empty;
//    public float MeanConfidence { get; set; }
//}

//public class TextExtractionService : ITextExtractionImageService, IDisposable
//{
//    private readonly string _tessDataPath;
//    private readonly ILogger<TextExtractionService> _logger;
//    private readonly TesseractEngine _engine;
//    private readonly SemaphoreSlim _engineLock = new(1, 1);

//    private static readonly string[] PdfContentTypes = { "application/pdf" };

//    public TextExtractionService(IWebHostEnvironment environment, ILogger<TextExtractionService> logger)
//    {
//        _logger = logger;
//        _tessDataPath = Path.Combine(environment.ContentRootPath, "tessdata");

//        if (!Directory.Exists(_tessDataPath))
//            throw new DirectoryNotFoundException($"tessdata folder not found at {_tessDataPath}");

//        _engine = new TesseractEngine(_tessDataPath, "ara", EngineMode.LstmOnly);
//        _engine.SetVariable("tessedit_pageseg_mode", "6");
//        _engine.SetVariable("preserve_interword_spaces", "1");
//        _engine.SetVariable("language_model_penalty_non_dict_word", "0.3");
//    }

//    public async Task<OcrResult> ExtractTextAsync(IFormFile file)
//    {
//        if (file is null || file.Length == 0)
//            throw new ArgumentException("No file was provided.", nameof(file));

//        using var ms = new MemoryStream();
//        await file.CopyToAsync(ms);
//        ms.Position = 0;
//        byte[] rawBytes = ms.ToArray();

//        bool isPdf = PdfContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase)
//                     || Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase);

//        return isPdf
//            ? await Task.Run(() => RecognizePdf(rawBytes))
//            : await Task.Run(() => RecognizeSinglePage(Preprocess(rawBytes)));
//    }

//    // Handles multi-page PDFs: renders each page to an image, OCRs it, then concatenates.
//    private OcrResult RecognizePdf(byte[] pdfBytes)
//    {
//        var textBuilder = new StringBuilder();
//        var confidences = new List<float>();

//        using var pdfStream = new MemoryStream(pdfBytes);
//        var pageCount = PDFtoImage.Conversion.GetPageCount(pdfStream);

//        for (int i = 0; i < pageCount; i++)
//        {
//            pdfStream.Position = 0;

//            using SKBitmap bitmap = PDFtoImage.Conversion.ToImage(
//                pdfStream,
//                page: i,
//                options: new RenderOptions(Dpi: 300));

//            using var skImage = SKImage.FromBitmap(bitmap);
//            using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
//            byte[] pageBytes = data.ToArray();

//            byte[] processedBytes = PreprocessMagickBytes(pageBytes); // لسه بتستخدم Magick للتحسين فقط، مش للتحويل
//            var pageResult = RecognizeSinglePage(processedBytes);

//            if (!string.IsNullOrWhiteSpace(pageResult.Text))
//            {
//                textBuilder.AppendLine($"--- Page {i + 1} ---");
//                textBuilder.AppendLine(pageResult.Text);
//                textBuilder.AppendLine();
//            }

//            confidences.Add(pageResult.MeanConfidence);
//        }

//        return new OcrResult
//        {
//            Text = textBuilder.ToString().Trim(),
//            MeanConfidence = confidences.Count > 0 ? confidences.Average() : 0f
//        };
//    }
//    private OcrResult RecognizeSinglePage(byte[] imageBytes)
//    {
//        _engineLock.Wait();
//        try
//        {
//            using var pix = Pix.LoadFromMemory(imageBytes);
//            using var page = _engine.Process(pix);

//            var text = page.GetText()?.Trim() ?? string.Empty;

//            return new OcrResult
//            {
//                Text = NormalizeArabicText(text),
//                MeanConfidence = page.GetMeanConfidence()
//            };
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Tesseract recognition failed.");
//            throw;
//        }
//        finally
//        {
//            _engineLock.Release();
//        }
//    }

//    // Preprocessing pipeline starting from raw uploaded image bytes.
//    private static byte[] Preprocess(byte[] imageBytes)
//    {
//        using var image = new MagickImage(imageBytes);
//        ApplyEnhancements(image);
//        return image.ToByteArray(MagickFormat.Png);
//    }

//    // Preprocessing pipeline starting from an already-rendered PDF page (Magick bytes).
//    private static byte[] PreprocessMagickBytes(byte[] pageBytes)
//    {
//        using var image = new MagickImage(pageBytes);
//        ApplyEnhancements(image);
//        return image.ToByteArray(MagickFormat.Png);
//    }

//    private static void ApplyEnhancements(MagickImage image)
//    {
//        if (image.Width < 2000)
//        {
//            var factor = 2000.0 / image.Width;
//            image.Resize((uint)(image.Width * factor), (uint)(image.Height * factor));
//        }

//        image.ColorType = ColorType.Grayscale;
//        image.Despeckle();
//        image.ContrastStretch(new Percentage(2), new Percentage(2));
//        image.AutoThreshold(AutoThresholdMethod.OTSU);
//        image.Deskew(new Percentage(40));
//    }

//    private static string NormalizeArabicText(string text)
//    {
//        return text
//            .Replace("\u200c", "")
//            .Replace("\u200b", "")
//            .Replace("  ", " ")
//            .Trim();
//    }

//    public void Dispose()
//    {
//        _engine?.Dispose();
//        _engineLock?.Dispose();
//    }
//}