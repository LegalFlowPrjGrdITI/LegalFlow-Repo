using Google.Protobuf.Collections;
using LegalFlow.Entities.Enums.AI;
using LegalFlow.Infrastructure.AI.Constants;
using Qdrant.Client.Grpc;
using Condition = Qdrant.Client.Grpc.Condition;
using QdrantClient = Qdrant.Client.QdrantClient;
namespace LegalFlow.Infrastructure.AI.Qdrant;

public class QdrantIndexer : IQdrantIndexer
{
    private readonly QdrantClient _client;
    private const string CollectionName = QdrantCollections.Admin;

    // text-embedding-3-small
    private const ulong VectorSize = 1536;

    // text-embedding-3-large
    //private const ulong VectorSize = 3072;

    public QdrantIndexer(QdrantClient client)
    {
        _client = client;
    }

    //UpsertAsync
    #region UpsertAsync
    public async Task IndexChunksAsync(IndexChunksDTO dto)
    {
        if (dto.Chunks.Count != dto.Vectors.Count)
            throw new InvalidOperationException(
                $"Chunks count ({dto.Chunks.Count}) does not match vectors count ({dto.Vectors.Count}).");

        await CreateCollectionIfNotExistsAsync(dto.CollectionName);

        var points = new List<PointStruct>(dto.Chunks.Count);

        for (int i = 0; i < dto.Chunks.Count; i++)
        {
            var point = new PointStruct
            {
                Id = new PointId
                {
                    Uuid = Guid.NewGuid().ToString()
                },
                Vectors = dto.Vectors[i]
            };

            // Required payload
            point.Payload.Add(PayloadKeys.Text, dto.Chunks[i]);
            point.Payload.Add(PayloadKeys.DocumentId, dto.DocumentId.ToString());
            point.Payload.Add(PayloadKeys.SourceFile, dto.FileName);
            point.Payload.Add(PayloadKeys.PathFile, dto.PathFile);
            point.Payload.Add(PayloadKeys.CollectionName, dto.CollectionName);
            point.Payload.Add(PayloadKeys.ChunkIndex, i);

            // Optional payload
            if (dto.CategoryId.HasValue)
                point.Payload.Add(PayloadKeys.CategroyId, dto.CategoryId.Value.ToString());

            if (!string.IsNullOrWhiteSpace(dto.Category))
                point.Payload.Add(PayloadKeys.Category, dto.Category);

            if (dto.LawyerId.HasValue)
                point.Payload.Add(PayloadKeys.LawyerId, dto.LawyerId.Value.ToString());

            if (dto.CaseId.HasValue)
                point.Payload.Add(PayloadKeys.CaseId, dto.CaseId.Value.ToString());

            if (dto.ConsultationId.HasValue)
                point.Payload.Add(PayloadKeys.ConsultationId, dto.ConsultationId.Value.ToString());

            points.Add(point);
        }

        await _client.UpsertAsync(dto.CollectionName, points);
    }
    #endregion

    #region Create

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

        //create index 
        await CreateIndexForCollectionAsync(
            collectionName,
            new[]
            {
                PayloadKeys.CategroyId,
                PayloadKeys.CollectionName,
            });
    }



    public async Task CreateCollectionAsync(string collectionName, CollectionType type)
    {
        var indexes = type switch
        {
            CollectionType.Admin => new[]
            {
                PayloadKeys.CategroyId,
                PayloadKeys.Category,
                PayloadKeys.DocumentId
             },

            CollectionType.Lawyer => new[]
            {
                PayloadKeys.CategroyId,
                PayloadKeys.LawyerId,
                PayloadKeys.DocumentId
            },

            CollectionType.LawyerAndClient => new[]
            {
                PayloadKeys.LawyerId,
                PayloadKeys.CaseId,
                PayloadKeys.DocumentId,
                PayloadKeys.ConsultationId,
                PayloadKeys.CategroyId,
                PayloadKeys.TextType,
                PayloadKeys.TextContent,
                PayloadKeys.Title
            },

            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        await CreateCollectionWithIndexesAsync(collectionName, indexes);
    }
    private async Task CreateCollectionWithIndexesAsync(string collectionName, IEnumerable<string> indexes)
    {
        var collections = await _client.ListCollectionsAsync();

        if (collections.Any(c => c == collectionName))
            return;

        await CreateCollectionAsync(collectionName);

        await CreateIndexForCollectionAsync(collectionName, indexes);
    }
    #region Helpers

    public async Task CreateIndexForCollectionAsync(string collectionName, IEnumerable<string> payloadKeys)
    {
        var collections = await _client.ListCollectionsAsync();

        if (!collections.Any(c => c == collectionName))
            return;

        foreach (var filedName in payloadKeys)
            await _client.CreatePayloadIndexAsync(collectionName, filedName, PayloadSchemaType.Keyword);
    }
    #endregion
    #endregion



    #region Search

    public async Task<List<SearchResult>> SearchAsync(float[] vector, int limit)
    {
        var points = await _client.SearchAsync(
            collectionName: QdrantCollections.Admin,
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
            // 1. جلب الكولكشنز المتاحة في Qdrant
            var existingCollectionsResponse = await _client.ListCollectionsAsync();

            // تحويل الأسماء إلى ToLower() لمنع مشاكل الـ Case-Sensitivity
            var existingCollectionNames = existingCollectionsResponse
                .Select(c => c.ToLowerInvariant())
                .ToHashSet();

            // 2. تصفية الكولكشنز المطلوبة المتاحة فعلياً
            var validSearchRequests = searchRequestDTO.Collections
                .Where(x => !string.IsNullOrWhiteSpace(x.CollectionName) &&
                            existingCollectionNames.Contains(x.CollectionName.ToLowerInvariant()))
                .ToList();

            if (!validSearchRequests.Any())
            {
                return new List<SearchResult>();
            }

            // 3. تنفيذ الاستعلام بشكل متوازي (Parallel Tasks)
            var searchTasks = validSearchRequests.Select(x =>
                _client.SearchAsync(
                    collectionName: x.CollectionName,
                    vector: searchRequestDTO.Vector,
                    filter: x.Filter,
                    limit: (ulong)searchRequestDTO.TopKPerSection));

            var searchResults = await Task.WhenAll(searchTasks);

            // 4. دمج النتائج وفرزها بحسب الـ Score الأعلى
            var points = searchResults
                .SelectMany(x => x)
                .OrderByDescending(x => x.Score)
                .Take((int)searchRequestDTO.TopKPerSection * 2)
                .ToList();

            var results = new List<SearchResult>();

            foreach (var p in points)
            {
                // 5. قراءة الـ Payload بطريقة مرنة تعتمد على Case-Insensitive Matching
                string extractedText = GetPayloadValue(p.Payload, PayloadKeys.Text, "text");
                string sourceFile = GetPayloadValue(p.Payload, PayloadKeys.SourceFile, "source_file", "sourcefile");
                string docIdStr = GetPayloadValue(p.Payload, PayloadKeys.DocumentId, "document_id", "documentid");

                Guid.TryParse(docIdStr, out Guid docId);

                // إضافة النتيجة فقط إذا تحققت من وجود نص
                if (!string.IsNullOrWhiteSpace(extractedText))
                {
                    results.Add(new SearchResult
                    {
                        Id = docId,
                        Score = p.Score,
                        Text = extractedText,
                        DocumentId = docId,
                        SourceFile = sourceFile
                    });
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Qdrant Search Error: {ex}");
            throw;
        }
    }

    // جلب كل مقاطع (chunks) مستند واحد مرتبة حسب ترتيبها الأصلي، بدون بحث متجهي.
    // يُستخدم لتمرير المستند كاملاً للنموذج ليجيب على الأسئلة المباشرة وغير المباشرة.
    public async Task<List<SearchResult>> GetAllChunksByDocumentAsync(
        string collectionName, Guid documentId, int maxChunks = 300)
    {
        if (documentId == Guid.Empty)
            return new List<SearchResult>();

        if (!await CollectionExistsAsync(collectionName))
            return new List<SearchResult>();

        var filter = new Filter
        {
            Must =
            {
                new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = PayloadKeys.DocumentId,
                        Match = new Match { Keyword = documentId.ToString() }
                    }
                }
            }
        };

        var response = await _client.ScrollAsync(
            collectionName: collectionName,
            filter: filter,
            limit: (uint)maxChunks,
            payloadSelector: true);

        var results = new List<SearchResult>();

        foreach (var p in response.Result)
        {
            var text = GetPayloadValue(p.Payload, PayloadKeys.Text, "text");
            if (string.IsNullOrWhiteSpace(text))
                continue;

            results.Add(new SearchResult
            {
                DocumentId = documentId,
                Score = 1f,
                Text = text,
                SourceFile = GetPayloadValue(p.Payload, PayloadKeys.SourceFile, "source_file", "sourcefile"),
                ChunkIndex = GetPayloadIntValue(p.Payload, PayloadKeys.ChunkIndex, "chunk_index", "chunkindex")
            });
        }

        return results
            .OrderBy(r => r.ChunkIndex)
            .ToList();
    }

    // Helper Method لقراءة قيم الـ Payload بأمان بغض النظر عن حالة الأحرف
    private string GetPayloadValue(MapField<string, Value> payload, params string[] possibleKeys)
    {
        if (payload == null) return string.Empty;

        foreach (var key in possibleKeys)
        {
            // بحث حيادي بدون الاهتمام بـ Case-Sensitivity
            var match = payload.FirstOrDefault(k => k.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.Key))
            {
                var val = match.Value;
                if (val.HasStringValue) return val.StringValue;
                return val.ToString().Trim('"');
            }
        }

        return string.Empty;
    }

    private int GetPayloadIntValue(MapField<string, Value> payload, params string[] possibleKeys)
    {
        if (payload == null) return 0;

        foreach (var key in possibleKeys)
        {
            var match = payload.FirstOrDefault(k => k.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.Key))
            {
                var val = match.Value;
                if (val.HasIntegerValue) return (int)val.IntegerValue;
                if (int.TryParse(val.ToString().Trim('"'), out var parsed)) return parsed;
            }
        }

        return 0;
    }

    #endregion

    #region Read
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

    #endregion

    #region Delete 
    public async Task DeleteCollectionAsync(string collectionName)
    {
        var collections = await _client.ListCollectionsAsync();

        if (!collections.Any(c => c == collectionName))
            return;

        await _client.DeleteCollectionAsync(collectionName);
    }

    public async Task DeleteDocumentAsync(Guid documentId)
    {
        if (documentId == Guid.Empty)
            throw new ArgumentException(nameof(documentId));

        var filter = new Filter
        {
            Must =
            {
                new Condition
                {
                    Field = new FieldCondition
                    {
                        Key = "documentId",
                        Match = new Match
                        {
                            Keyword = documentId.ToString()
                        }
                    }
                }
            }
        };

        await _client.DeleteAsync(CollectionName, filter);
    }

    public async Task DeleteAsync(string collectionName, Filter filter)
    {
        try
        {
            await _client.DeleteAsync(collectionName: collectionName, filter: filter);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    #endregion

}