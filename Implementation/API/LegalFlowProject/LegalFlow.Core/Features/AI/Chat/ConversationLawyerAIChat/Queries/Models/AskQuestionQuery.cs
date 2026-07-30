using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;

public sealed class AskQuestionChatLawyerAIQuery : IRequest<Response<AskQuestionResponse>>
{
    public IFormFile? File { get; set; }
    public string Question { get; set; } = string.Empty;
    public Guid? ConversationId { get; set; }
}