

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public record GetDocumentByLaywerIdQuery() : IRequest<Response<List<Results.DocumentLawyerResponse>>>;
