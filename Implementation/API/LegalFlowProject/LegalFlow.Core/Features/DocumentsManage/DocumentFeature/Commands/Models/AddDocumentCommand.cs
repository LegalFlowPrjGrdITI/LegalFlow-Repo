using LegalFlow.Core.Common.Behaviors;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public class AddDocumentCommand : IRequest<Response<string>>, IFileUploadRequest
{
    public Guid CategoryId { get; set; }
    public Guid? CaseId { get; set; }
    public Guid? SessionId { get; set; }
    public Guid? ConsultationId { get; set; }
    public IFormFile FormFile { get; set; }

    public long FileSizeInBytes =>
        FormFile?.Length ?? 0;
}
