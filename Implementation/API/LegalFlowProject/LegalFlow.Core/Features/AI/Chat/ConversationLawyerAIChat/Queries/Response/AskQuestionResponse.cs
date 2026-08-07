namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

public sealed record SourceResponse(
    Guid DocumentId,
    string FileName,
    int ChunkIndex,
    float Score
);
public sealed record AskQuestionResponse(
        Guid ConversationId,
    string Answer,
        List<SourceResponse> Sources

);



