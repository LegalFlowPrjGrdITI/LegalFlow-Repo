namespace LegalFlow.Core.Features.AI.Chat.DocumentFeature.Command.Models;

public class AddDocumentCommand : IRequest<Response<string>>
{
    public Guid CategoryId { get; set; }
    public Guid? CaseId { get; set; }
    public Guid? SessionId { get; set; }
    public Guid? ConsultationId { get; set; }
    public IFormFile FormFile { get; set; }
}
