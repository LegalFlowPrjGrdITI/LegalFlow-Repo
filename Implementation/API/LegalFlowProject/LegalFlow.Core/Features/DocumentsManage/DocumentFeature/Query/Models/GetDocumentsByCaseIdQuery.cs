
namespace LegalFlow.Core.Features.Documents.Queries.Models
{
    public class GetDocumentsByCaseIdQuery : IRequest<Response<List<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>>>
    {
        public Guid CaseId { get; set; }
        public GetDocumentsByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }
}
