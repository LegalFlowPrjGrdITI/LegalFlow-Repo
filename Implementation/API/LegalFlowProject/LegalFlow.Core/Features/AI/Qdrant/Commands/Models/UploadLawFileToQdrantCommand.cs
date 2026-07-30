namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public sealed record UploadLawFileToQdrantCommand(
    CollectionType CollectionType,
    Guid DocumentId,
    Guid? CategoryId,
    string? Category,
    Guid? LawyerId,
    Guid? CaseId,
    Guid? ConsultationId,
    string FileName,
    string PathFile,
    string Extension
) : IRequest<Response<string>>;