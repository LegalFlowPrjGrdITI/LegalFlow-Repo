using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantIndexer
{
    Task CreateCollectionAsync(string collectionName);

    Task CreateCollectionIfNotExistsAsync(string collectionName);

    Task DeleteCollectionAsync(string collectionName);

    Task IndexChunksAsync(string fileName, string pathFile, List<string> chunks, List<float[]> vectors);


    Task<List<SearchResult>> SearchAsync(float[] vector, int limit);

    Task<bool> CollectionExistsAsync(string collectionName);
}
