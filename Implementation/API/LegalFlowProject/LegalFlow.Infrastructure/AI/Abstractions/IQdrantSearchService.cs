namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantSearchService
{
    Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO, string question);

    // Return the full content of a single document (all chunks, ordered) for full-context answering.
    Task<List<SearchResult>> GetDocumentChunksAsync(string collectionName, Guid documentId, int maxChunks = 300);
}