using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

public class QdrantIndexer
{
    private readonly QdrantClient _client;
    private const string CollectionName = QdrantCollections.LegalDocuments;

    public QdrantIndexer(QdrantClient client)
    {
        _client = client;
    }

    public async Task IndexChunksAsync(
        string fileName,
        string lawName,
        List<string> chunks,
        List<float[]> vectors)
    {
        var points = new List<PointStruct>();

        for (int i = 0; i < chunks.Count; i++)
        {
            var point = new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = vectors[i]
            };

            point.Payload.Add("text", chunks[i]);
            point.Payload.Add("source_file", fileName);
            point.Payload.Add("law_name", lawName);
            point.Payload.Add("chunk_index", i);

            points.Add(point);
        }

        await _client.UpsertAsync(CollectionName, points);
    }
}