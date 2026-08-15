using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Handlers;

public class SendClientChatMessageCommandHandler :

    ResponseHandler,
    IRequestHandler<SendClientChatMessageCommand, ClientChatMessageDto>
{
    private readonly IRepositoryManager _repository;
    //private readonly ILegalAgenticRagService _ragService;

    public SendClientChatMessageCommandHandler(
        IRepositoryManager repository,
        //ILegalAgenticRagService ragService,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repository = repository;
        //_ragService = ragService;
    }

    public async Task<ClientChatMessageDto> Handle(SendClientChatMessageCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _repository.ConversationClientAI
            .GetConversationWithMessagesAndFindingsAsync(request.ConversationId);

        if (conversation == null)
            throw new Exception("المحادثة غير موجودة.");

        // 1. Add User Message
        var userMsg = new ConversationClientAIMessage(
            Guid.NewGuid(),
            conversation.Id,
            MessageRole.User,
            request.UserMessage,
            MessageType.Text
        );
        conversation.AddMessage(userMsg);

        //// 2. Query Agentic RAG based on ConversationMode
        //string aiReplyText = await _ragService.AskRagAgentAsync(
        //    conversation.ConversationMode,
        //    conversation.CurrentDocumentId,
        //    request.UserMessage,
        //    cancellationToken
        //);

        //// 3. Add AI Message
        //var aiMsg = new ConversationClientAIMessage(
        //    Guid.NewGuid(),
        //    conversation.Id,
        //    MessageRole.Assistant,
        //    aiReplyText,
        //    MessageType.Text
        //);
        //conversation.AddMessage(aiMsg);

        //await _repository.SaveChangesAsync();

        //return new ClientChatMessageDto(
        //    aiMsg.Id,
        //    (int)aiMsg.Role,
        //    (int)aiMsg.Type,
        //    aiMsg.Content,
        //    aiMsg.FilePath,
        //    aiMsg.CreatedAt,
        //    new List<ClientAnalysisFindingDto>()
        //);

        return null;
    }
}