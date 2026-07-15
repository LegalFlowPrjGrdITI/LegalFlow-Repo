

namespace LegalFlow.Core.Features.Documents.Commands.Models
{
    public class DeleteDocumentCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public DeleteDocumentCommand(Guid id) => Id = id;
    }
}
