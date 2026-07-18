using LegalFlow.Infrastructure.AI.Qdrant.Constants;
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
    public async Task IndexChunksAsync(IndexChunksDTO indexChunksDTO)
    {
        if (indexChunksDTO.Chunks.Count != indexChunksDTO.Vectors.Count)
        {
            throw new InvalidOperationException(
                $"Chunks count ({indexChunksDTO.Chunks.Count}) does not match vectors count ({indexChunksDTO.Vectors.Count}).");
        }

        var points = new List<PointStruct>();

        for (int i = 0; i < indexChunksDTO.Chunks.Count; i++)
        {
            var point = new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = indexChunksDTO.Vectors[i]
            };

            point.Payload.Add(PayloadKeys.Text, indexChunksDTO.Chunks[i]);
            point.Payload.Add(PayloadKeys.SourceFile, indexChunksDTO.FileName);
            point.Payload.Add(PayloadKeys.CollectionName, indexChunksDTO.CollectionName);
            point.Payload.Add(PayloadKeys.PathFile, indexChunksDTO.PathFile);
            point.Payload.Add(PayloadKeys.DocumentId, indexChunksDTO.DocumentId);
            point.Payload.Add(PayloadKeys.ChunkIndex, i);
            point.Payload.Add(PayloadKeys.CategroyId, indexChunksDTO.CategroyId);

            points.Add(point);
        }
        await CreateCollectionIfNotExistsAsync(indexChunksDTO.CollectionName ?? CollectionName);

        await _client.UpsertAsync(indexChunksDTO.CollectionName ?? CollectionName, points);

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

        await _client.CreatePayloadIndexAsync(
            collectionName,
            PayloadKeys.CategroyId,
            PayloadSchemaType.Integer);

        await _client.CreatePayloadIndexAsync(
            collectionName,
            PayloadKeys.CollectionName,
            PayloadSchemaType.Keyword);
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
            SourceFile = point.Payload[PayloadKeys.SourceFile].StringValue,
            DocumentId = Guid.Parse(point.Payload[PayloadKeys.DocumentId].StringValue),

            Text = point.Payload[PayloadKeys.Text].StringValue,

            ChunkIndex = (int)point.Payload[PayloadKeys.ChunkIndex].IntegerValue

        }).ToList();
    }
    public async Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO)
    {

        try
        {

            // 1- Search
            var collections = await _client.ListCollectionsAsync();

            var searchTasks = searchRequestDTO.CollectionNames
                .Where(collection => collections.Contains(collection))
                .Select(collection =>
                    _client.SearchAsync(
                        collectionName: collection,
                        vector: searchRequestDTO.Vector,
                        filter: searchRequestDTO.QdrantFilter,
                        limit: (ulong)searchRequestDTO.TopKPerSection));
            var searchResults = await Task.WhenAll(searchTasks);

            var points = searchResults
                .SelectMany(x => x)
                .OrderByDescending(x => x.Score)
                .Take((int)searchRequestDTO.TopKPerSection)
                .ToList();

            // 2- Convert to List<SearchResult>
            var results = points.Select(p => new SearchResult
            {
                Id = Guid.Parse(p.Payload[PayloadKeys.DocumentId].StringValue),

                Score = p.Score,

                Text = p.Payload.TryGetValue(PayloadKeys.Text, out var textValue)
                    ? textValue.StringValue
                    : string.Empty,

                DocumentId = Guid.Parse(p.Payload[PayloadKeys.DocumentId].StringValue),

                SourceFile = p.Payload.TryGetValue(PayloadKeys.SourceFile, out var sourceValue)
                    ? sourceValue.StringValue
                    : string.Empty

            }).ToList();

            return results;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }
    }

    public async Task<bool> CollectionExistsAsync(string collectionName)
    {
        var collections = await _client.ListCollectionsAsync();

        return collections.Any(c => c == collectionName);
    }

    public async Task EnsurePayloadIndexesAsync()
    {
        await _client.CreatePayloadIndexAsync(
            collectionName: CollectionName,
            fieldName: PayloadKeys.DocumentId,
            schemaType: PayloadSchemaType.Keyword
        );

        await _client.CreatePayloadIndexAsync(
            collectionName: CollectionName,
            fieldName: PayloadKeys.CategroyId,
            schemaType: PayloadSchemaType.Keyword
        );

        await _client.CreatePayloadIndexAsync(
            collectionName: CollectionName,
            fieldName: PayloadKeys.SourceFile,
            schemaType: PayloadSchemaType.Keyword
        );
    }
}