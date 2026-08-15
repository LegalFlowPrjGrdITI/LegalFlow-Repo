namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;

public record IndexDocumentCommand(Guid DocumentId, Guid UserId) : IRequest<Response<bool>>;


