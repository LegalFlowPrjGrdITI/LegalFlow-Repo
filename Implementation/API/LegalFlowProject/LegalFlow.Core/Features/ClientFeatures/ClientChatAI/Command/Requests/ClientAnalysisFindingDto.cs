namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;

public record ClientAnalysisFindingDto(
    string ClauseTitle,
    string IssueDescription,
    string Recommendation,
    int RiskLevel
);

public record ClientChatMessageDto(
    Guid Id,
    int Role,
    int Type,
    string Content,
    string? FilePath,
    DateTime CreatedAt,
    List<ClientAnalysisFindingDto> Findings
);

public record ConversationClientAIDto(
    Guid Id,
    string Title,
    int ConversationMode,
    Guid? CurrentDocumentId,
    List<ClientChatMessageDto> Messages
);