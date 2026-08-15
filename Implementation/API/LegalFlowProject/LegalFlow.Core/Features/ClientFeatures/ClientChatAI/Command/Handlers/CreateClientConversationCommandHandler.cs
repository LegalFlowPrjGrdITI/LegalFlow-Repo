using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Handlers;

public class CreateClientConversationCommandHandler : ResponseHandler,
    IRequestHandler<CreateClientConversationCommand, Response<ConversationClientAIDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    public CreateClientConversationCommandHandler(IRepositoryManager repository,
                IStringLocalizer<SharedResources> stringLocalizer,
                IMediator mediator)
        : base(stringLocalizer)
    {
        _repository = repository;
        _mediator = mediator;
    }

    public async Task<Response<ConversationClientAIDto>> Handle(CreateClientConversationCommand request, CancellationToken cancellationToken)
    {
        var ClientId = (await _mediator.Send(new GetUserIdQuery())).Data;
        var conversation = new ConversationClientAI(ClientId, request.Title, request.ConversationMode);

        if (request.DocumentId.HasValue)
        {
            conversation.SetCurrentDocumentMode(request.DocumentId.Value);
        }

        // Welcome Message
        var welcomeMsg = new ConversationClientAIMessage(
            Guid.NewGuid(),
            conversation.Id,
            MessageRole.Assistant,
            "مرحباً بك! أنا مساعدك القانوني الذكي. كيف يمكنني مساعدتك اليوم؟",
            MessageType.Text
        );

        conversation.AddMessage(welcomeMsg);

        await _repository.ConversationClientAI.AddAsync(conversation);
        await _repository.SaveChangesAsync();

        var result = new ConversationClientAIDto(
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
                new List<ClientAnalysisFindingDto>()
            )).ToList()


        );
        return Success(result, null, "تم انشاء المحادثة بنجاح");
    }
}