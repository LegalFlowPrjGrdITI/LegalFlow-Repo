namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public class DeleteDocumentCommand : IRequest<Response<string>>
{
    public Guid Id { get; set; }
    public DeleteDocumentCommand(Guid id) => Id = id;
}

public record DeleteCaseDocumentCommand(Guid DocumentId) : IRequest<Response<bool>>;