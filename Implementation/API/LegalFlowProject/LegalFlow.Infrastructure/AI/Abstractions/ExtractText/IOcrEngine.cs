namespace LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

public interface IOcrEngine
{
    /// <summary>
    /// Runs preprocessing + OCR on a single image and returns normalized text.
    /// Thread-safe: safe to call concurrently from multiple requests.
    /// </summary>
    Task<OcrResult> RecognizeAsync(byte[] rawImageBytes);
}
