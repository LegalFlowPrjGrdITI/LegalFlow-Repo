

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public record GetLawyerDocumentsQuery(Guid LawyerId) : IRequest<Response<List<Results.DocumentLawyerResponse>>>;
