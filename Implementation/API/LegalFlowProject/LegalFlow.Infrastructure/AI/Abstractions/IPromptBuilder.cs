using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IPromptBuilder
{
    Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context);

    //for chat lawyer ai 
    Task<string> BuildPrompt(IEnumerable<ConversationLawyerAIMessage> history, string question, IEnumerable<SearchResult> context);

    //for chat client ai 
    Task<string> BuildPrompt(
            IEnumerable<ConversationClientAIMessage> history,
            string userQuestion,
            IEnumerable<SearchResult> searchResults);
}
