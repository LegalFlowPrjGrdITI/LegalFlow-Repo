using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Models;

public sealed record AddConversationMessagesLawyerAICommand()
    : IRequest<Response<ConversationLawyerAIDto>>;
