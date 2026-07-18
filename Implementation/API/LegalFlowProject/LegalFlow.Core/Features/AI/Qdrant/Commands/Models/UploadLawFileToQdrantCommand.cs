namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public record UploadLawFileToQdrantCommand(
    string FileName,
    string PathFile,
    string Extention,
    string CollectionName,
    string CategoryId,
    string DocumentId
) : IRequest<Response<string>>;