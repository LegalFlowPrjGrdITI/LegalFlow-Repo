namespace LegalFlow.Core.Features.AI.QdrantClientFeature.Commands.Models;

public sealed record CreateCollectionCommand(string CollectionName)
    : IRequest<Response<string>>;
public sealed record DeleteCollectionCommand(string CollectionName)
    : IRequest<Response<string>>;
public sealed record CreateCollectionIfNotExistsCommand(string CollectionName)
    : IRequest<Response<string>>;
public sealed record UpsertCommand(QdrantPoint Point, string CollectionName)
    : IRequest<Response<string>>;

public sealed class QdrantPoint
{
    public Guid Id { get; set; }
    public float[] Vector { get; set; } = [];
    public Dictionary<string, object> Payload { get; set; } = [];
}
