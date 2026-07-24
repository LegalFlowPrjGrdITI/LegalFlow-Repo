namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantSearchService
{
    Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO, string question);
}