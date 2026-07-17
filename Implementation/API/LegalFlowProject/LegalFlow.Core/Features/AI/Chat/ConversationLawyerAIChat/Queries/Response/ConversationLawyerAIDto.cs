namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

public sealed record ConversationLawyerAIDto(
    Guid Id,
    string Title,
    string LastMessage,
    DateTime LastMessageAt,
    int MessageCount);
