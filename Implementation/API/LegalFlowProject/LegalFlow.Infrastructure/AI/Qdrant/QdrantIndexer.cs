using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using LegalFlow.Infrastructure.AI.Results;
using Qdrant.Client.Grpc;

namespace LegalFlow.Infrastructure.AI.Qdrant;

public class QdrantIndexer : IQdrantIndexer
{
    private readonly QdrantClient _client;
    private const string CollectionName = QdrantCollections.LegalDocuments;

    // text-embedding-3-small
    private const ulong VectorSize = 1536;

    // text-embedding-3-large
    //private const ulong VectorSize = 3072;

    public QdrantIndexer(QdrantClient client)
    {
        _client = client;
    }

    //UpsertAsync
    public async Task IndexChunksAsync(string fileName, string pathFile, List<string> chunks, List<float[]> vectors)
    {
        if (chunks.Count != vectors.Count)
        {
            throw new InvalidOperationException(
                $"Chunks count ({chunks.Count}) does not match vectors count ({vectors.Count}).");
        }


        var points = new List<PointStruct>();

        for (int i = 0; i < chunks.Count; i++)
        {
            var point = new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = vectors[i]
            };

            point.Payload.Add(PayloadKeys.Text, chunks[i]);
            point.Payload.Add(PayloadKeys.SourceFile, fileName);
            point.Payload.Add(PayloadKeys.PathFile, pathFile);
            point.Payload.Add(PayloadKeys.DocumentId, Guid.NewGuid().ToString());
            point.Payload.Add(PayloadKeys.ChunkIndex, i);

            points.Add(point);
        }

        await _client.UpsertAsync(CollectionName, points);

    }

    public async Task CreateCollectionAsync(string collectionName)
    {
        await _client.CreateCollectionAsync(
          collectionName,
          new VectorParams
          {
              Size = VectorSize,
              Distance = Distance.Cosine
          });
    }

    public async Task CreateCollectionIfNotExistsAsync(string collectionName)
    {
        var collections = await _client.ListCollectionsAsync();

        if (collections.Any(c => c == collectionName))
            return;

        await CreateCollectionAsync(collectionName);
    }

    public async Task DeleteCollectionAsync(string collectionName)
    {
        var collections = await _client.ListCollectionsAsync();

        if (!collections.Any(c => c == collectionName))
            return;

        await _client.DeleteCollectionAsync(collectionName);
    }

    public async Task<List<SearchResult>> SearchAsync(float[] vector, int limit)
    {
        var points = await _client.SearchAsync(
            collectionName: QdrantCollections.LegalDocuments,
            vector: vector,
            limit: (ulong)limit);

        return points.Select(point => new SearchResult
        {
            Score = point.Score,

            DocumentId = Guid.Parse(
                point.Payload[PayloadKeys.DocumentId].StringValue),

            Text = point.Payload[PayloadKeys.Text].StringValue,

            ChunkIndex = (int)point.Payload[PayloadKeys.ChunkIndex].IntegerValue

        }).ToList();
    }

    public async Task<bool> CollectionExistsAsync(string collectionName)
    {
        var collections = await _client.ListCollectionsAsync();

        return collections.Any(c => c == collectionName);
    }

}