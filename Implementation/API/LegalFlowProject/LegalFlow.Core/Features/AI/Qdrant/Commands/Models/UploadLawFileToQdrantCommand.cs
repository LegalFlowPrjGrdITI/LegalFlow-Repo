using LegalFlow.Entities.Enums.AI;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

//public record UploadLawFileToQdrantCommand(
//    string FileName,
//    string PathFile,
//    string Extention,
//    string CollectionName,
//    string CategoryId,
//    string DocumentId
//) : IRequest<Response<string>>;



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