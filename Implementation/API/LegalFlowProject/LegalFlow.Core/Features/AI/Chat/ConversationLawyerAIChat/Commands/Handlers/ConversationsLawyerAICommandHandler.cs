using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;
using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Handlers;


public class ConversationsLawyerAICommandHandler : ResponseHandler,
 IRequestHandler<AddConversationMessagesLawyerAICommand, Response<ConversationLawyerAIDto>>,
 IRequestHandler<DeleteConversationMessagesLawyerAICommand, Response<string>>
{
    private readonly IMediator _mediator;
    private readonly IRepositoryManager _repository;

    public ConversationsLawyerAICommandHandler(
          IStringLocalizer<SharedResources> stringLocalizer,
          IRepositoryManager repository,
          IMediator mediator) : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<Response<ConversationLawyerAIDto>> Handle(AddConversationMessagesLawyerAICommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var conversation = new ConversationLawyerAI(userId, "");
            await _repository.ConversationLawyerAIRepository.AddAsync(conversation);
            await _repository.SaveChangesAsync();

            var result = new ConversationLawyerAIDto(conversation.Id, "", "", DateTime.Now, 0);
            return Success(result, null, "Success To Start A New Conversation");
        }
        catch (Exception)
        {
            return BadRequest<ConversationLawyerAIDto>("Failed To Start A New Conversation");

            throw;
        }
    }

    public async Task<Response<string>> Handle(DeleteConversationMessagesLawyerAICommand request, CancellationToken cancellationToken)
    {
        try
        {

            var conversation = await _repository.ConversationLawyerAIRepository.GetByIdAsync(request.id);
            if (conversation is null)
                return BadRequest<string>("Failed To Delete Conversation");

            await _repository.ConversationLawyerAIRepository.DeleteAsync(conversation);
            await _repository.SaveChangesAsync();

            return Success<string>(null, null, "Success To Delete This Conversation");
        }
        catch (Exception)
        {
            return BadRequest<string>("Failed To Delete Conversation");

            throw;
        }
    }
}
