using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Results;

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public record GetDocumentJsonByIdQuery(Guid Id) : IRequest<Response<DocumentJsonResult>>;

