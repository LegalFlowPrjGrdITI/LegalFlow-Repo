using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IPromptBuilder
{
    Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context);
}
