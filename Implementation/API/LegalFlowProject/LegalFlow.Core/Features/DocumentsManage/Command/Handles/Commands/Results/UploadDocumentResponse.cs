using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;

public sealed record UploadDocumentResponse
{
    public Guid DocumentId { get; init; }
    public string FileName { get; init; } = default!;
    public DocumentStatus Status { get; init; }
}