namespace LegalFlow.Core.Features.AI.Structering.Queries.Models;

public sealed record OCRExtractFileTextQuery(IFormFile File) : IRequest<Response<ExtractedDocumentResult>>;

