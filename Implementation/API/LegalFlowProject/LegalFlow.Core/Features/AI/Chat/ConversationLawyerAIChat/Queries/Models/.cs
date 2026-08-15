using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;

public sealed class AskQuestionChatLawyerAIQuery : IRequest<Response<AskQuestionResponse>>
{
    public IFormFile? File { get; set; }
    public string Question { get; set; } = string.Empty;
    public Guid? ConversationId { get; set; }
}

public sealed record GetConversationsLawyerAIQuery

    : IRequest<Response<List<ConversationLawyerAIDto>>>;
public sealed record GetConversationMessagesLawyerAIQuery(
    Guid ConversationId)
    : IRequest<Response<List<ConversationMessageLawyerAIDto>>>;