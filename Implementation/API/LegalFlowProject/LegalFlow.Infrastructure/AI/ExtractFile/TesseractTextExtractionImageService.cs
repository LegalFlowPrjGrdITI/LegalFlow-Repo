//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Logging;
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

//    // TesseractEngine is not thread-safe; either pool engines or serialize access.
//    // Here we serialize access with a semaphore since engine construction is expensive.
//    public TextExtractionService(IWebHostEnvironment environment, ILogger<TextExtractionService> logger)
//    {
//        _logger = logger;
//        _tessDataPath = Path.Combine(environment.ContentRootPath, "tessdata");

//        if (!Directory.Exists(_tessDataPath))
//            throw new DirectoryNotFoundException($"tessdata folder not found at {_tessDataPath}");

//        _engine = new TesseractEngine(_tessDataPath, "ara", EngineMode.LstmOnly);
//    }

//    public async Task<OcrResult> ExtractTextAsync(IFormFile image)
//    {
//        using var ms = new MemoryStream();
//        await image.CopyToAsync(ms);
//        ms.Position = 0;

//        byte[] imageBytes = ms.ToArray();

//        return await Task.Run(() => Recognize(imageBytes));
//    }

//    private OcrResult Recognize(byte[] imageBytes)
//    {
//        _engineLock.Wait();
//        try
//        {
//            using var pix = Pix.LoadFromMemory(imageBytes);
//            using var processedPix = Preprocess(pix);
//            using var page = _engine.Process(processedPix);

//            return new OcrResult
//            {
//                Text = page.GetText()?.Trim() ?? string.Empty,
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

//    private static Pix Preprocess(Pix pix)
//    {
//        // Deskew and convert to grayscale-friendly binarization improves accuracy
//        // on scanned/photographed documents.
//        var deskewed = pix.Deskew();
//        return deskewed;
//    }

//    public void Dispose()
//    {
//        _engine?.Dispose();
//        _engineLock?.Dispose();
//    }
//}






using ImageMagick;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Tesseract;

namespace LegalFlow.Infrastructure.AI.ExtractFile;

public class OcrResult
{
    public string Text { get; set; } = string.Empty;
    public float MeanConfidence { get; set; }
}

public class TextExtractionService : ITextExtractionImageService, IDisposable
{
    private readonly string _tessDataPath;
    private readonly ILogger<TextExtractionService> _logger;
    private readonly TesseractEngine _engine;
    private readonly SemaphoreSlim _engineLock = new(1, 1);

    // TesseractEngine is not thread-safe; either pool engines or serialize access.
    // Here we serialize access with a semaphore since engine construction is expensive.
    public TextExtractionService(IWebHostEnvironment environment, ILogger<TextExtractionService> logger)
    {
        _logger = logger;
        _tessDataPath = Path.Combine(environment.ContentRootPath, "tessdata");

        if (!Directory.Exists(_tessDataPath))
            throw new DirectoryNotFoundException($"tessdata folder not found at {_tessDataPath}");

        // Make sure ara.traineddata in this folder is the "tessdata_best" version
        // (https://github.com/tesseract-ocr/tessdata_best) — it's noticeably more
        // accurate for Arabic than the default fast/standard model.
        // Use "ara+eng" instead of "ara" if documents mix Arabic with English/numbers.
        _engine = new TesseractEngine(_tessDataPath, "ara", EngineMode.LstmOnly);

        // PSM 6 = assume a single uniform block of text (good for paragraphs/pages).
        // Use "4" instead if the source documents have multiple columns.
        _engine.SetVariable("tessedit_pageseg_mode", "6");
        _engine.SetVariable("preserve_interword_spaces", "1");
        _engine.SetVariable("language_model_penalty_non_dict_word", "0.3");
    }

    public async Task<OcrResult> ExtractTextAsync(IFormFile image)
    {
        if (image is null || image.Length == 0)
            throw new ArgumentException("No file was provided.", nameof(image));

        using var ms = new MemoryStream();
        await image.CopyToAsync(ms);
        ms.Position = 0;

        byte[] rawBytes = ms.ToArray();
        byte[] processedBytes = Preprocess(rawBytes);

        return await Task.Run(() => Recognize(processedBytes));
    }

    private OcrResult Recognize(byte[] imageBytes)
    {
        _engineLock.Wait();
        try
        {
            using var pix = Pix.LoadFromMemory(imageBytes);
            using var page = _engine.Process(pix);

            var text = page.GetText()?.Trim() ?? string.Empty;

            return new OcrResult
            {
                Text = NormalizeArabicText(text),
                MeanConfidence = page.GetMeanConfidence()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tesseract recognition failed.");
            throw;
        }
        finally
        {
            _engineLock.Release();
        }
    }

    // Image preprocessing tuned for Arabic OCR accuracy:
    // upscaling, grayscale, despeckle, contrast stretch, binarization, deskew.
    private static byte[] Preprocess(byte[] imageBytes)
    {
        using var image = new MagickImage(imageBytes);

        // Upscale small/low-DPI images — Tesseract performs better above ~300 DPI equivalent.
        if (image.Width < 2000)
        {
            var factor = 2000.0 / image.Width;
            image.Resize((uint)(image.Width * factor), (uint)(image.Height * factor));
        }

        image.ColorType = ColorType.Grayscale;
        image.Despeckle();
        image.ContrastStretch(new Percentage(2), new Percentage(2));
        image.AutoThreshold(AutoThresholdMethod.OTSU);
        image.Deskew(new Percentage(40));

        return image.ToByteArray(MagickFormat.Png);
    }

    // Cleans up common Arabic OCR artifacts (zero-width joiners, double spaces).
    private static string NormalizeArabicText(string text)
    {
        return text
            .Replace("\u200c", "") // zero-width non-joiner
            .Replace("\u200b", "") // zero-width space
            .Replace("  ", " ")
            .Trim();
    }

    public void Dispose()
    {
        _engine?.Dispose();
        _engineLock?.Dispose();
        _engineLock.Dispose();
    }
}