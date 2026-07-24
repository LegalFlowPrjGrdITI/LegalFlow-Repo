//namespace LegalFlow.Infrastructure.AI.tests;

//public interface IQdrantCollectionService
//{
//    // Create
//    Task CreateCollectionAsync(
//        string collectionName,
//        VectorParams vectorsConfig,
//        CancellationToken cancellationToken = default);

//    Task CreateCollectionAsync(
//        string collectionName,
//        VectorParamsMap vectorsConfig,
//        CancellationToken cancellationToken = default);

//    // Exists
//    Task<bool> CollectionExistsAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default);

//    // Delete
//    Task DeleteCollectionAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default);

//    // Update Collection
//    Task UpdateCollectionAsync(
//        string collectionName,
//        OptimizersConfigDiff? optimizersConfig = null,
//        HnswConfigDiff? hnswConfig = null,
//        QuantizationConfigDiff? quantizationConfig = null,
//        VectorParamsDiffMap? vectorsConfig = null,
//        CollectionParamsDiff? collectionParams = null,
//        StrictModeConfig? strictModeConfig = null,
//        Dictionary<string, Value>? metadata = null,
//        CancellationToken cancellationToken = default);

//    // Named Dense Vector
//    Task CreateDenseVectorAsync(
//        string collectionName,
//        string vectorName,
//        int size,
//        Distance distance,
//        CancellationToken cancellationToken = default);

//    // Named Sparse Vector
//    Task CreateSparseVectorAsync(
//        string collectionName,
//        string vectorName,
//        SparseVectorParams sparseConfig,
//        CancellationToken cancellationToken = default);

//    // Delete Named Vector
//    Task DeleteVectorAsync(
//        string collectionName,
//        string vectorName,
//        CancellationToken cancellationToken = default);

//    // Collection Info
//    Task<CollectionInfo> GetCollectionInfoAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default);

//    // Aliases
//    Task CreateAliasAsync(
//        string aliasName,
//        string collectionName,
//        CancellationToken cancellationToken = default);

//    Task DeleteAliasAsync(
//        string aliasName,
//        CancellationToken cancellationToken = default);

//    Task<IReadOnlyCollection<string>> ListCollectionsAsync(
//        CancellationToken cancellationToken = default);

//    Task<IReadOnlyCollection<AliasDescription>> ListAliasesAsync(
//        CancellationToken cancellationToken = default);

//    Task<IReadOnlyCollection<AliasDescription>> ListCollectionAliasesAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default);
//}


//using Qdrant.Client;
//using Qdrant.Client.Grpc;

//public sealed class QdrantCollectionService : IQdrantCollectionService
//{
//    private readonly QdrantClient _client;

//    public QdrantCollectionService(QdrantClient client)
//    {
//        _client = client;
//    }

//    public async Task CreateCollectionAsync(
//        string collectionName,
//        VectorParams vectorsConfig,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.CreateCollectionAsync(
//            collectionName,
//            vectorsConfig,
//            cancellationToken: cancellationToken);
//    }

//    public async Task CreateCollectionAsync(
//        string collectionName,
//        VectorParamsMap vectorsConfig,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.CreateCollectionAsync(
//            collectionName,
//            vectorsConfig,
//            cancellationToken: cancellationToken);
//    }

//    public Task<bool> CollectionExistsAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default)
//        => _client.CollectionExistsAsync(collectionName, cancellationToken);

//    public Task DeleteCollectionAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default)
//        => _client.DeleteCollectionAsync(collectionName, cancellationToken);

//    public Task UpdateCollectionAsync(
//        string collectionName,
//        OptimizersConfigDiff? optimizersConfig = null,
//        HnswConfigDiff? hnswConfig = null,
//        QuantizationConfigDiff? quantizationConfig = null,
//        VectorParamsDiffMap? vectorsConfig = null,
//        CollectionParamsDiff? collectionParams = null,
//        StrictModeConfig? strictModeConfig = null,
//        Dictionary<string, Value>? metadata = null,
//        CancellationToken cancellationToken = default)
//    {
//        return _client.UpdateCollectionAsync(
//            collectionName: collectionName,
//            optimizersConfig: optimizersConfig,
//            hnswConfig: hnswConfig,
//            quantizationConfig: quantizationConfig,
//            vectorsConfig: vectorsConfig,
//            paramsDiff: collectionParams,
//            strictModeConfig: strictModeConfig,
//            metadata: metadata,
//            cancellationToken: cancellationToken);
//    }

//    public Task CreateDenseVectorAsync(
//        string collectionName,
//        string vectorName,
//        int size,
//        Distance distance,
//        CancellationToken cancellationToken = default)
//    {
//        return _client.CreateVectorNameAsync(new CreateVector
//        {
//            CollectionName = collectionName,
//            VectorName = vectorName,
//            DenseConfig = new VectorParams
//            {
//                Size = (ulong)size,
//                Distance = distance
//            }
//        }, cancellationToken);
//    }

//    public Task CreateSparseVectorAsync(
//        string collectionName,
//        string vectorName,
//        SparseVectorParams sparseConfig,
//        CancellationToken cancellationToken = default)
//    {
//        return _client.CreateVectorNameAsync(new CreateVector
//        {
//            CollectionName = collectionName,
//            VectorName = vectorName,
//            SparseConfig = sparseConfig
//        }, cancellationToken);
//    }

//    public Task DeleteVectorAsync(
//        string collectionName,
//        string vectorName,
//        CancellationToken cancellationToken = default)
//    {
//        return _client.DeleteVectorNameAsync(new DeleteVector
//        {
//            CollectionName = collectionName,
//            VectorName = vectorName
//        }, cancellationToken);
//    }

//    public Task<CollectionInfo> GetCollectionInfoAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default)
//        => _client.GetCollectionInfoAsync(collectionName, cancellationToken);

//    public Task CreateAliasAsync(
//        string aliasName,
//        string collectionName,
//        CancellationToken cancellationToken = default)
//        => _client.CreateAliasAsync(aliasName, collectionName, cancellationToken);

//    public Task DeleteAliasAsync(
//        string aliasName,
//        CancellationToken cancellationToken = default)
//        => _client.DeleteAliasAsync(aliasName, cancellationToken);

//    public async Task<IReadOnlyCollection<string>> ListCollectionsAsync(
//        CancellationToken cancellationToken = default)
//    {
//        var collections = await _client.ListCollectionsAsync(cancellationToken);

//        return collections
//            .Select(x => x.Name)
//            .ToList();
//    }

//    public Task<IReadOnlyCollection<AliasDescription>> ListAliasesAsync(
//        CancellationToken cancellationToken = default)
//        => _client.ListAliasesAsync(cancellationToken);

//    public Task<IReadOnlyCollection<AliasDescription>> ListCollectionAliasesAsync(
//        string collectionName,
//        CancellationToken cancellationToken = default)
//        => _client.ListCollectionAliasesAsync(collectionName, cancellationToken);
//}