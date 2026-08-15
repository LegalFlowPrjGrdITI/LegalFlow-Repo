using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.DTOs;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Models;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Queries.Handlers;


public class GetClientConversationsQueryHandler :
    ResponseHandler,
    IRequestHandler<GetClientConversationsQuery, Response<List<ConversationSummaryDto>>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    public GetClientConversationsQueryHandler(IRepositoryManager repository,
                IStringLocalizer<SharedResources> stringLocalizer,
                IMediator mediator)
        : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<Response<List<ConversationSummaryDto>>> Handle(GetClientConversationsQuery request, CancellationToken cancellationToken)
    {
        var ClientId = (await _mediator.Send(new GetUserIdQuery())).Data;
        var conversations = await _repository.ConversationClientAI
            .GetClientConversationsAsync(ClientId);

        var res = conversations.Select(c => new ConversationSummaryDto(
            c.Id,
            c.Title,
            (int)c.ConversationMode,
            c.CurrentDocumentId,
            c.CreatedAt,
            c.Messages.LastOrDefault()?.Content
        )).ToList();

        return Success(res);
    }
}