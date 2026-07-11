using LegalFlow.Core.Features.AI.QdrantClientFeature.Constants;
using LegalFlow.Core.Features.AI.QdrantClientFeature.Queries.Models;
using Qdrant.Client;

namespace LegalFlow.Core.Features.AI.QdrantClientFeature.Queries.Handlers;


public class QdrantClientQueryHandler :
    ResponseHandler,
    IRequestHandler<SearchByVectorAndLimitQuery, List<SearchResult>>,
    IRequestHandler<CollectionExistsQuery, bool>
{
    #region Fileds
    private readonly QdrantClient _client;

    // for text-embedding-3-small
    private const ulong VectorSize = 1536;

    // for text-embedding-3-large
    //private const ulong VectorSize = 3072;

    #endregion
    #region Constructors
    public QdrantClientQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        QdrantClient client) : base(stringLocalizer)
    {
        _client = client;
    }


    #endregion
    #region Handle Functions
    public async Task<List<SearchResult>> Handle(SearchByVectorAndLimitQuery request, CancellationToken cancellationToken)
    {
        var points = await _client.SearchAsync(
            collectionName: QdrantCollections.LegalDocuments,
            vector: request.Vector,
            limit: (ulong)request.Limit);

        return points.Select(point => new SearchResult
        {
            Score = point.Score,

            DocumentId = Guid.Parse(
                point.Payload[PayloadKeys.DocumentId].StringValue),

            Text =
                point.Payload[PayloadKeys.Text].StringValue,

            ChunkIndex =
                (int)point.Payload[PayloadKeys.ChunkIndex].IntegerValue

        }).ToList();
    }

    public async Task<bool> Handle(CollectionExistsQuery request, CancellationToken cancellationToken)
    {
        var collections = await _client.ListCollectionsAsync();

        return collections.Any(c => c == request.CollectionName);
    }


    #endregion
}