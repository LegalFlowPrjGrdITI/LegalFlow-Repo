namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Models;

public sealed record DeleteConversationMessagesLawyerAICommand(Guid id)
    : IRequest<Response<string>>;