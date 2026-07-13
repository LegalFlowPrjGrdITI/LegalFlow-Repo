namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers.Models;

public class AddDocumentCommand : IRequest<Response<string>>
{
    public Guid CategoryId { get; set; }
    //public Guid? CaseId { get; private set; }
    //public Guid? SessionId { get; private set; }
    //public Guid? ConsultationId { get; private set; }
    public IFormFile FormFile { get; set; }
}
