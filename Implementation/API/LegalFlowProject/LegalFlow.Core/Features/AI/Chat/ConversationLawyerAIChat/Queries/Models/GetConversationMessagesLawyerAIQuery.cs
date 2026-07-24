using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;

public sealed record GetConversationMessagesLawyerAIQuery(
    Guid ConversationId)
    : IRequest<Response<List<ConversationMessageLawyerAIDto>>>;