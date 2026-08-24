using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IPromptBuilder
{
    Task<string> BuildPrompt(string question, IEnumerable<SearchResult> context);

    //for chat lawyer ai
    Task<string> BuildPrompt(IEnumerable<ConversationLawyerAIMessage> history, string question, IEnumerable<SearchResult> context);

    // for chat lawyer ai — grounded document mode (RAG على الملف المرفوع في الشات + مصادر Qdrant الأخرى كـ fallback)
    Task<string> BuildLawyerDocumentPrompt(
        IEnumerable<ConversationLawyerAIMessage> history,
        string question,
        IEnumerable<SearchResult> uploadedDocChunks,
        string uploadedDocName,
        IEnumerable<SearchResult> otherSourceChunks);

    //for chat client ai 
    Task<string> BuildPrompt(
            IEnumerable<ConversationClientAIMessage> history,
            string userQuestion,
            IEnumerable<SearchResult> searchResults);
}
