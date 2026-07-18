using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Models;

public sealed class AskQuestionQuery : IRequest<Response<AskQuestionResponse>>
{
    public IFormFile? File { get; set; }
    public string Question { get; set; } = string.Empty;
    public Guid? ConversationId { get; set; }
}