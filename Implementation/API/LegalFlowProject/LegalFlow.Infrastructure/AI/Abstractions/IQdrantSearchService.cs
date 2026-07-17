using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantSearchService
{
    Task<List<SearchResult>> SearchAsync(string question);
}