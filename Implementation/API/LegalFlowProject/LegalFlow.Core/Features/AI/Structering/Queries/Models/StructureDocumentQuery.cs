namespace LegalFlow.Core.Features.AI.Structering.Queries.Models;

public sealed record StructureDocumentQuery(string RawText) : IRequest<Response<DocumentJsonResult>>;
