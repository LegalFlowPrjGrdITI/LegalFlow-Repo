using LegalFlow.Entities.Models.Chats.LawyerChatAI;
using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IPromptBuilder
{
    Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context);
    Task<string> BuildPrompt(IEnumerable<ConversationLawyerAIMessage> history, string question, IEnumerable<SearchResult> context);
}
