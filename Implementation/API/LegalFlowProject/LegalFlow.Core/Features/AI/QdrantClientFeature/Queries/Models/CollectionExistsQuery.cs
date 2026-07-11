namespace LegalFlow.Core.Features.AI.QdrantClientFeature.Queries.Models;

public sealed record CollectionExistsQuery(string CollectionName)
    : IRequest<bool>;
