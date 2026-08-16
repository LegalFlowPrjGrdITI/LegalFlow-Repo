using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Handlers;

public class GetConversationMessagesLawyerAIQueryHandler
    : ResponseHandler,
      IRequestHandler<GetConversationMessagesLawyerAIQuery, Response<List<ConversationMessageLawyerAIDto>>>
{
    private readonly IRepositoryManager _repository;

    public GetConversationMessagesLawyerAIQueryHandler(
        IRepositoryManager repository,
        IStringLocalizer<SharedResources> localizer)
        : base(localizer)
    {
        _repository = repository;
    }

    public async Task<Response<List<ConversationMessageLawyerAIDto>>> Handle(GetConversationMessagesLawyerAIQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var messages = await _repository
            .ConversationLawyerAIMessageRepository
            .GetByConversationIdAsync(request.ConversationId);

            var result = messages
                .Select(x => new ConversationMessageLawyerAIDto(
                    x.Id,
                    x.Role,
                    x.Content,
                    x.FilePath ?? "",
                    x.Type,
                    x.CreatedAt))
                .ToList();

            return Success(result, null, "Success To Fetch Messages");


        }
        catch (Exception)
        {
            return BadRequest<List<ConversationMessageLawyerAIDto>>("Fail To Fetch Conversations");

        }
    }
}
