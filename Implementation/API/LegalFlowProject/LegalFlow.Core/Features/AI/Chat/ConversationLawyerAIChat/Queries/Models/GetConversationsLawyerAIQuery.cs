using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;

public sealed record GetConversationsLawyerAIQuery
    : IRequest<Response<List<ConversationLawyerAIDto>>>;
