namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.DTOs;

public record ConversationSummaryDto(
    Guid Id,
    string Title,
    int ConversationMode,
    Guid? CurrentDocumentId,
    DateTime CreatedAt,
    string? LastMessageSnippet
);