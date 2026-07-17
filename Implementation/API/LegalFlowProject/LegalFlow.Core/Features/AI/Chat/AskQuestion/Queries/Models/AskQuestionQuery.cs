using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Models;

public sealed record AskQuestionQuery(
    string Question,
   Guid? ConversationId

) : IRequest<Response<AskQuestionResponse>>;