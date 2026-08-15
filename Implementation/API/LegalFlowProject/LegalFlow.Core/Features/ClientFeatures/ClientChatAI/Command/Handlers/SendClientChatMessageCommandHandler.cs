using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Models;
using LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Requests;
using LegalFlow.Entities.Models.Chats.ClientChatAI;
using LegalFlow.Infrastructure.AI.Constants;

namespace LegalFlow.Core.Features.ClientFeatures.ClientChatAI.Command.Handlers;

public class SendClientChatMessageCommandHandler :
    ResponseHandler,
    IRequestHandler<SendClientChatMessageCommand, Response<ClientChatMessageDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IAIManager _aiManager;
    private readonly IMediator _mediator;

    public SendClientChatMessageCommandHandler(
        IRepositoryManager repository,
        IStringLocalizer<SharedResources> stringLocalizer,
        IAIManager aiManager,
        IMediator mediator)
        : base(stringLocalizer)
    {
        _repository = repository;
        _aiManager = aiManager;
        _mediator = mediator;
    }

    public async Task<Response<ClientChatMessageDto>> Handle(SendClientChatMessageCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch Conversation with Messages
        var conversation = await _repository.ConversationClientAI
            .GetConversationWithMessagesAndFindingsAsync(request.ConversationId);

        if (conversation == null)
            throw new Exception("المحادثة غير موجودة.");

        // 2. Add and Save User Message
        var userMsg = new ConversationClientAIMessage(
            Guid.NewGuid(),
            conversation.Id,
            MessageRole.User,
            request.UserMessage,
            MessageType.Text
        );
        conversation.AddMessage(userMsg);
        await _repository.ConversationClientAIMessageRepository.AddAsync(userMsg);

        // 3. Process RAG Question & Retrieve AI Response
        var (aiAnswerText, findings) = await ProcessClientQuestionAsync(request.UserMessage, conversation);

        // 4. Add Assistant Message
        var aiMsg = new ConversationClientAIMessage(
            Guid.NewGuid(),
            conversation.Id,
            MessageRole.Assistant,
            aiAnswerText,
            MessageType.Text
        );
        await _repository.ConversationClientAIMessageRepository.AddRangeAsync(new List<ConversationClientAIMessage>
        {
            userMsg,aiMsg
        });

        // Save DB changes via Repository Manager
        await _repository.SaveChangesAsync();

        // 5. Map & Return DTO Response
        return Success(new ClientChatMessageDto(
            aiMsg.Id,
            (int)aiMsg.Role,
            (int)aiMsg.Type,
            aiMsg.Content,
            aiMsg.FilePath,
            aiMsg.CreatedAt,
            findings
        ));
    }

    #region Helpers

    private async Task<(string Answer, List<ClientAnalysisFindingDto> Findings)> ProcessClientQuestionAsync(
        string userQuestion, ConversationClientAI conversation)
    {
        // Fetch last messages history for chat context
        var history = await _repository.ConversationClientAIMessageRepository
            .GetLastMessagesAsync(conversation.Id, 5);

        // Search vectors in Qdrant
        var searchRequest = BuildSearchRequest(conversation.ConversationMode, conversation.CurrentDocumentId);
        var searchResults = (await _aiManager.QdrantSearchService.SearchAsync(searchRequest, userQuestion)).ToList();

        // Build System Prompt with context
        var prompt = await _aiManager.PromptBuilder.BuildPrompt(
            history,
            userQuestion,
            searchResults);

        // Get LLM Response
        var aiAnswer = await _aiManager.ChatService.AskAsync(prompt);

        return (aiAnswer, new List<ClientAnalysisFindingDto>());
    }

    private static SearchRequestDTO BuildSearchRequest(ConversationMode mode, Guid? currentDocumentId)
    {
        var collections = new List<CollectionSearchDTO>
        {
            new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin
            }
        };

        // Filter search if conversation is tied to a specific document
        if (mode == ConversationMode.CurrentDocument && currentDocumentId.HasValue)
        {
            collections.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin
            });
        }

        return new SearchRequestDTO
        {
            TopKPerSection = 5,
            Collections = collections
        };
    }

    #endregion
}