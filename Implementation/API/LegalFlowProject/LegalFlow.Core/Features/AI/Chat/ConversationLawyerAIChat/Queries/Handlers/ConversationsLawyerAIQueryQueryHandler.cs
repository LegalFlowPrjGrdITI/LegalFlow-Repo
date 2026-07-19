using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;
using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Handlers;

public class ConversationsLawyerAIQueryQueryHandler : ResponseHandler,
 IRequestHandler<GetConversationsLawyerAIQuery, Response<List<ConversationLawyerAIDto>>>
{
    private readonly IMediator _mediator;
    private readonly IRepositoryManager _repository;

    public ConversationsLawyerAIQueryQueryHandler(
          IStringLocalizer<SharedResources> stringLocalizer,
          IRepositoryManager repository,
          IMediator mediator) : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<Response<List<ConversationLawyerAIDto>>> Handle(GetConversationsLawyerAIQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var conversations = await _repository
                .ConversationLawyerAIRepository
                .GetByUserIdAsync(userId);

            var result = conversations
                .Select(c =>
                {
                    var lastMessage = c.Messages
                        .OrderByDescending(m => m.CreatedAt)
                        .FirstOrDefault();

                    return new ConversationLawyerAIDto(
                        c.Id,
                        c.Title,
                        lastMessage?.Content ?? string.Empty,
                        lastMessage?.CreatedAt ?? c.CreatedAt,
                        c.Messages.Count);
                })
                .OrderByDescending(x => x.LastMessageAt)
                .ToList();

            return Success(result, null, "Success To Fetch Conversations");

        }
        catch (Exception)
        {
            return BadRequest<List<ConversationLawyerAIDto>>("Fail To Fetch Conversations");

        }
    }
}