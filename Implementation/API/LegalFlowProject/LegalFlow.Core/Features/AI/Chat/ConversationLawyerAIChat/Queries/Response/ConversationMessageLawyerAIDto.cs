using LegalFlow.Entities.Enums.Conversations;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

public sealed record ConversationMessageLawyerAIDto(
    Guid Id,
    MessageRole Role,
    string Content,
    string? FilePath,
    MessageType Type,
    DateTime CreatedAt);