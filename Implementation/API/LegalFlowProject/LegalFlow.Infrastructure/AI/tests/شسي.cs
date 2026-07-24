//using Qdrant.Client.Grpc;

//namespace Application.Abstractions.VectorDatabase;

//public interface IQdrantPayloadService
//{
//    #region Payload

//    Task SetPayloadAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default);

//    Task SetPayloadByFilterAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        Filter filter,
//        CancellationToken cancellationToken = default);

//    Task OverwritePayloadAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default);

//    Task OverwritePayloadByFilterAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        Filter filter,
//        CancellationToken cancellationToken = default);

//    Task ClearPayloadAsync(
//        string collectionName,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default);

//    Task ClearPayloadByFilterAsync(
//        string collectionName,
//        Filter filter,
//        CancellationToken cancellationToken = default);

//    Task DeletePayloadKeysAsync(
//        string collectionName,
//        IEnumerable<string> keys,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default);

//    Task DeletePayloadKeysByFilterAsync(
//        string collectionName,
//        IEnumerable<string> keys,
//        Filter filter,
//        CancellationToken cancellationToken = default);

//    #endregion

//    #region Payload Index

//    Task CreatePayloadIndexAsync(
//        string collectionName,
//        string fieldName,
//        CancellationToken cancellationToken = default);

//    #endregion

//    #region Facets

//    Task<FacetResponse> FacetAsync(
//        string collectionName,
//        string key,
//        Filter? filter = null,
//        bool exact = false,
//        ulong? limit = null,
//        CancellationToken cancellationToken = default);

//    #endregion
//}
//public sealed class QdrantPayloadService : IQdrantPayloadService
//{
//    private readonly QdrantClient _client;

//    public QdrantPayloadService(QdrantClient client)
//    {
//        _client = client;
//    }

//    #region Payload

//    public async Task SetPayloadAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.SetPayloadAsync(
//            collectionName: collectionName,
//            payload: payload,
//            ids: ids.ToArray(),
//            cancellationToken: cancellationToken);
//    }

//    public async Task SetPayloadByFilterAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        Filter filter,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.SetPayloadAsync(
//            collectionName: collectionName,
//            payload: payload,
//            filter: filter,
//            cancellationToken: cancellationToken);
//    }

//    public async Task OverwritePayloadAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.OverwritePayloadAsync(
//            collectionName: collectionName,
//            payload: payload,
//            ids: ids.ToArray(),
//            cancellationToken: cancellationToken);
//    }

//    public async Task OverwritePayloadByFilterAsync(
//        string collectionName,
//        Dictionary<string, Value> payload,
//        Filter filter,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.OverwritePayloadAsync(
//            collectionName: collectionName,
//            payload: payload,
//            filter: filter,
//            cancellationToken: cancellationToken);
//    }

//    public async Task ClearPayloadAsync(
//        string collectionName,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.ClearPayloadAsync(
//            collectionName: collectionName,
//            ids: ids.ToArray(),
//            cancellationToken: cancellationToken);
//    }

//    public async Task ClearPayloadByFilterAsync(
//        string collectionName,
//        Filter filter,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.ClearPayloadAsync(
//            collectionName: collectionName,
//            filter: filter,
//            cancellationToken: cancellationToken);
//    }

//    public async Task DeletePayloadKeysAsync(
//        string collectionName,
//        IEnumerable<string> keys,
//        IEnumerable<ulong> ids,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.DeletePayloadAsync(
//            collectionName: collectionName,
//            keys: keys.ToArray(),
//            ids: ids.ToArray(),
//            cancellationToken: cancellationToken);
//    }

//    public async Task DeletePayloadKeysByFilterAsync(
//        string collectionName,
//        IEnumerable<string> keys,
//        Filter filter,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.DeletePayloadAsync(
//            collectionName: collectionName,
//            keys: keys.ToArray(),
//            filter: filter,
//            cancellationToken: cancellationToken);
//    }

//    #endregion

//    #region Payload Index

//    public async Task CreatePayloadIndexAsync(
//        string collectionName,
//        string fieldName,
//        CancellationToken cancellationToken = default)
//    {
//        await _client.CreatePayloadIndexAsync(
//            collectionName: collectionName,
//            fieldName: fieldName,
//            cancellationToken: cancellationToken);
//    }

//    #endregion

//    #region Facets

//    public async Task<FacetResponse> FacetAsync(
//        string collectionName,
//        string key,
//        Filter? filter = null,
//        bool exact = false,
//        ulong? limit = null,
//        CancellationToken cancellationToken = default)
//    {
//        return await _client.FacetAsync(
//            collectionName: collectionName,
//            key: key,
//            filter: filter,
//            exact: exact,
//            limit: limit,
//            cancellationToken: cancellationToken);
//    }

//    #endregion
//}