namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public record DeleteDocumentPointFromQdrantCommand(Guid Id) : IRequest<Response<string>>;
