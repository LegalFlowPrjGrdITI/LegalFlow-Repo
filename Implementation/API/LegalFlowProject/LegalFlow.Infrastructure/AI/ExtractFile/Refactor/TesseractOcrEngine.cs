using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using Tesseract;

namespace LegalFlow.Infrastructure.AI.ExtractFile.Ocr;

/// <summary>
/// Wraps the Tesseract engine. TesseractEngine is not thread-safe, so all
/// calls are serialized through a semaphore. Register as a Singleton.
/// </summary>
public sealed class TesseractOcrEngine : IOcrEngine, IDisposable
{
    private readonly ILogger<TesseractOcrEngine> _logger;
    private readonly TesseractEngine _engine;
    private readonly SemaphoreSlim _engineLock = new(1, 1);

    public TesseractOcrEngine(IWebHostEnvironment environment, ILogger<TesseractOcrEngine> logger)
    {
        _logger = logger;

        var tessDataPath = Path.Combine(environment.ContentRootPath, "tessdata");
        if (!Directory.Exists(tessDataPath))
            throw new DirectoryNotFoundException($"tessdata folder not found at {tessDataPath}");

        _engine = new TesseractEngine(tessDataPath, "ara", EngineMode.LstmOnly);
        _engine.SetVariable("tessedit_pageseg_mode", "6");
        _engine.SetVariable("preserve_interword_spaces", "1");
        _engine.SetVariable("language_model_penalty_non_dict_word", "0.3");
    }

    public async Task<OcrResult> RecognizeAsync(byte[] rawImageBytes)
    {

        try
        {
            var enhanced = ImagePreprocessor.Enhance(rawImageBytes);
            await _engineLock.WaitAsync();
            using var pix = Pix.LoadFromMemory(enhanced);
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

    private static string NormalizeArabicText(string text)
    {
        // Strip zero-width chars, then collapse runs of horizontal whitespace
        // (the original code's single ".Replace(\"  \", \" \")" only removed
        // one pair of spaces at a time and missed longer runs).
        var cleaned = text.Replace("\u200c", "").Replace("\u200b", "");
        cleaned = Regex.Replace(cleaned, "[ \t]+", " ");
        return cleaned.Trim();
    }

    public void Dispose()
    {
        _engine.Dispose();
        _engineLock.Dispose();
    }
}
