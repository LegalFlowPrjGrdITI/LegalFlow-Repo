using LegalFlow.Entities.Enums.Chats;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

public sealed record ConversationMessageLawyerAIDto(
    Guid Id,
    MessageRole Role,
    string Content,
    DateTime CreatedAt);