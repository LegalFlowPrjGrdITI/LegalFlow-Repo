using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;

public sealed record UploadDocumentResponse
{
    public Guid DocumentId { get; init; }
    public string FileName { get; init; } = default!;
    public DocumentStatus Status { get; init; }
}