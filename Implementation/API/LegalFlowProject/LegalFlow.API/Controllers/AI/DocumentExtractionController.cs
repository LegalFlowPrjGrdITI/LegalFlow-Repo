namespace LegalFlow.API.Controllers.AI;

using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;
using LegalFlow.Infrastructure.AI.ExtractFile.Structuring;
using Microsoft.AspNetCore.Mvc;

[AllowAnonymous]
public class DocumentExtractionController : AppControllerBase
{
    private readonly ITextExtractor _ocrService;
    private readonly IDocumentStructuringService _structuringService;
    private readonly ILogger<DocumentExtractionController> _logger;

    private const long MaxSizeBytes = 20 * 1024 * 1024; // 20 MB

    public DocumentExtractionController(
        ITextExtractor ocrService,
        IDocumentStructuringService structuringService,
        ILogger<DocumentExtractionController> logger)
    {
        _ocrService = ocrService;
        _structuringService = structuringService;
        _logger = logger;
    }

    private static readonly string[] AllowedTypes =
    {
        "image/png", "image/jpeg", "image/bmp", "image/tiff", "image/webp",
        "application/pdf"
    };

    [HttpPost("api/DocumentExtraction/ocr-to-document")]
    public async Task<ActionResult<GenerateDocumentRequest>> OcrToDocument(IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest("No file was uploaded.");

        bool isPdf = file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
                     || Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase);

        if (!AllowedTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase) && !isPdf)
            return BadRequest($"Unsupported content type: {file.ContentType}");

        const long maxSizeBytes = 20 * 1024 * 1024;
        if (file.Length > maxSizeBytes)
            return BadRequest("File exceeds maximum allowed size of 20 MB.");

        try
        {
            //var ocrResult = await _ocrService.ExtractAsync(file.OpenReadStream(), file.FileName);
            var ocrResult = await _mediator.Send(new OCRExtractFileTextQuery(file));

            if (string.IsNullOrWhiteSpace(ocrResult.Data.Text))
                return UnprocessableEntity("No text could be extracted from the file.");

            //var structuredDocument = await _structuringService.StructureAsync(ocrResult.Text);
            var structuredDocument = await _mediator.Send(new StructureDocumentQuery(ocrResult.Data.Text));
            return Ok(structuredDocument);
        }
        catch (OperationCanceledException)
        {
            return StatusCode(499, "Request was cancelled.");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Document structuring failed for file {FileName}", file.FileName);
            return StatusCode(502, "Failed to structure the extracted text into a document.");
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, "OCR-to-document pipeline failed for file {FileName}", file.FileName);
            //return StatusCode(500, "An error occurred while processing the file.");
            return StatusCode(500, ex.Message);
        }
    }
}