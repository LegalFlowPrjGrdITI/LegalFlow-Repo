using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Handlers;

public class GetConversationByIdQueryHandler :

    ResponseHandler,
    IRequestHandler<GetClientConversationByIdQuery, Response<ConversationClientAIDto>?>
{
    private readonly IRepositoryManager _repository;

    public GetConversationByIdQueryHandler(IRepositoryManager repository, IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repository = repository;
    }

    public async Task<Response<ConversationClientAIDto>?> Handle(GetClientConversationByIdQuery request, CancellationToken cancellationToken)
    {
        var conversation = await _repository.ConversationClientAI
            .GetConversationWithMessagesAndFindingsAsync(request.ConversationId);

        if (conversation == null)
            return null;

        var res = new ConversationClientAIDto(
            conversation.Id,
            conversation.Title,
            (int)conversation.ConversationMode,
            conversation.CurrentDocumentId,
            conversation.Messages.Select(m => new ClientChatMessageDto(
                m.Id,
                (int)m.Role,
                (int)m.Type,
                m.Content,
                m.FilePath,
                m.CreatedAt,
                m.Findings.Select(f => new ClientAnalysisFindingDto(
                    f.ClauseTitle,
                    f.IssueDescription,
                    f.Recommendation,
                    (int)f.RiskLevel
                )).ToList()
            )).ToList()
        );
        return Success(res);
    }
}