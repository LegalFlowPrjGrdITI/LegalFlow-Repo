namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;


public record IndexCaseCommand(Guid CaseId, Guid UserId) : IRequest<Response<bool>>;


