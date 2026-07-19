using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Models;


public sealed record UploadDocumentCommand : IRequest<UploadDocumentResponse>
{
    public IFormFile File { get; init; } = default!;
    public Guid? CaseId { get; init; }
    public Guid? SessionId { get; init; }
    public Guid? ConsultationId { get; init; }
    public Guid? DocumentCategoryId { get; init; }
}