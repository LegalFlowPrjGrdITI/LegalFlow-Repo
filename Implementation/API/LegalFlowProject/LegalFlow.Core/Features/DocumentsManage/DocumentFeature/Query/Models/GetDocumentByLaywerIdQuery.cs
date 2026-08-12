

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public record GetDocumentByLaywerIdQuery(Guid CategroyId) : IRequest<Response<List<Results.DocumentLawyerResponse>>>;
