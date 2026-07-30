using LegalFlow.Core.Features.AI.Qdrant.Commands.Results;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

public sealed record CreateCollectionCommand() : IRequest<Response<string>>;
public sealed record DeleteCollectionCommand(string CollectionName) : IRequest<Response<string>>;
public sealed record CreateCollectionIfNotExistsCommand(string CollectionName) : IRequest<Response<string>>;
public sealed record UpsertCommand(QdrantPoint Point, string CollectionName) : IRequest<Response<string>>;

