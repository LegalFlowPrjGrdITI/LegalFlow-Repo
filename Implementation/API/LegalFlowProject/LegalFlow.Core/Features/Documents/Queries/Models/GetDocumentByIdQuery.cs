

namespace LegalFlow.Core.Features.Documents.Queries.Models
{
    public class GetDocumentByIdQuery : IRequest<Response<DocumentResponse>>
    {
        public Guid Id { get; set; }
        public GetDocumentByIdQuery(Guid id) => Id = id;
    }
}
