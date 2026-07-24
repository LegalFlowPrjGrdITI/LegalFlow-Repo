using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;


public record UpdateDocumentStatusCommand : IRequest<Response<string>>
{
    public required Guid DocumentId { get; init; }
    public required DocumentStatus Status { get; init; }
    public string? ErrorMessage { get; init; }
}
