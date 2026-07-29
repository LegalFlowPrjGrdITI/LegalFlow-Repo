
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public record GetDocumentJsonByIdQuery(Guid Id) : IRequest<Response<GenerateDocumentRequest>>;

