using LegalFlow.Core.Common.Behaviors;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;


public sealed record UploadDocumentCommand : IRequest<UploadDocumentResponse>, IFileUploadRequest
{
    public IFormFile File { get; init; } = default!;
    public Guid? CaseId { get; init; }
    public Guid? SessionId { get; init; }
    public Guid? ConsultationId { get; init; }
    public Guid? DocumentCategoryId { get; init; }
    public long FileSizeInBytes => File?.Length ?? 0;


}