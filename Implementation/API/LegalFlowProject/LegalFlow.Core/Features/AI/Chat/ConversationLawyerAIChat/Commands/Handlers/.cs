using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Commands.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;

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
            return Success(result, null, "تم انشاء محادثة جديدة بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<ConversationLawyerAIDto>("فشل في انشاء محادثة جديدة");

            throw;
        }
    }

    public async Task<Response<string>> Handle(DeleteConversationMessagesLawyerAICommand request, CancellationToken cancellationToken)
    {
        try
        {

            var conversation = await _repository.ConversationLawyerAIRepository.GetByIdAsync(request.id);
            if (conversation is null)
                return BadRequest<string>("فشل في حذف المحادثة");

            await _repository.ConversationLawyerAIRepository.DeleteAsync(conversation);
            await _repository.SaveChangesAsync();

            return Success<string>(null, null, " تم حذف المحادثة بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<string>("فشل في حذف المحادثة");

            throw;
        }
    }
}