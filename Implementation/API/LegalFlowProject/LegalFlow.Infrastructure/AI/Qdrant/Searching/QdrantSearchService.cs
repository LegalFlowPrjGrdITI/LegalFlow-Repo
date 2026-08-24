namespace LegalFlow.Infrastructure.AI.Qdrant.Searching;

public sealed class QdrantSearchService : IQdrantSearchService
{
    private readonly IEmbedding _embeddingService;
    private readonly IQdrantIndexer _qdrantIndexer;

    public QdrantSearchService(IEmbedding embeddingService, IQdrantIndexer qdrantIndexer)
    {
        _embeddingService = embeddingService;
        _qdrantIndexer = qdrantIndexer;
    }

    public async Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO, string question)
    {
        var embedding = await _embeddingService.GetEmbeddingsAsync(question);
        searchRequestDTO.Vector = embedding;
        return await _qdrantIndexer.SearchAsync(searchRequestDTO);
    }

    public Task<List<SearchResult>> GetDocumentChunksAsync(string collectionName, Guid documentId, int maxChunks = 300)
        => _qdrantIndexer.GetAllChunksByDocumentAsync(collectionName, documentId, maxChunks);
}