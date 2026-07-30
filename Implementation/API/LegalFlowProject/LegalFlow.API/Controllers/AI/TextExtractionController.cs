namespace LegalFlow.API.Controllers.AI;

using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TextExtractionController : ControllerBase
{
    private readonly ITextExtractor _textExtractionService;
    private readonly ILogger<TextExtractionController> _logger;

    private static readonly string[] AllowedExtensions = { ".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".gif" };
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public TextExtractionController(
        ITextExtractor textExtractionService,
        ILogger<TextExtractionController> logger)
    {
        _textExtractionService = textExtractionService;
        _logger = logger;
    }

    [HttpPost("ocr")]
    public async Task<IActionResult> OCR(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest("No file was uploaded.");

        var allowedTypes = new[] { "image/png", "image/jpeg", "image/bmp", "image/tiff", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            return BadRequest($"Unsupported content type: {file.ContentType}");

        const long maxSizeBytes = 20 * 1024 * 1024; // 20 MB
        if (file.Length > maxSizeBytes)
            return BadRequest("File exceeds maximum allowed size of 20 MB.");

        try
        {
            var result = await _textExtractionService.ExtractAsync(file.OpenReadStream(), file.FileName);
            return Ok(result);
        }
        catch (OperationCanceledException)
        {
            return StatusCode(499, "Request was cancelled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OCR extraction failed for file {FileName}", file.FileName);
            return StatusCode(500, "An error occurred while processing the image.");
        }
    }


}
