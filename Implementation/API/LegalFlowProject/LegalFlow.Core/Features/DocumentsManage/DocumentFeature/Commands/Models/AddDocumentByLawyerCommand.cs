using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public class AddDocumentByLawyerCommand : IRequest<Response<string>>
{
    public List<AddDocumentByLawyerRequest> Files { get; set; }
}
