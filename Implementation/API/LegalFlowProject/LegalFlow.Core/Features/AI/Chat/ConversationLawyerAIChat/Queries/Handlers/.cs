using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Response;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Constants;

namespace LegalFlow.Core.Features.AI.Chat.ConversationLawyerAIChat.Queries.Handlers;


public class AskQuestionChatLawyerAIQueryHandler
    : ResponseHandler,
      IRequestHandler<AskQuestionChatLawyerAIQuery, Response<AskQuestionResponse>>
{
    #region Fields
    private readonly IAIManager _aiManager;
    private readonly IRepositoryManager _repository;
    private readonly IMediator _mediator;

    #endregion

    #region CTOR
    public AskQuestionChatLawyerAIQueryHandler(
  IStringLocalizer<SharedResources> localizer,
  IAIManager aiManager,
  IRepositoryManager repository,
  IMediator mediator)
  : base(localizer)
    {
        _aiManager = aiManager;
        _repository = repository;
        _mediator = mediator;
    }
    #endregion

    #region Handler
    public async Task<Response<AskQuestionResponse>> Handle(AskQuestionChatLawyerAIQuery request, CancellationToken cancellationToken)
    {
        await using var transaction = await _repository.BeginTransactionAsync();

        try
        {
            var lawyerId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var conversation = await GetOrCreateConversation(request, lawyerId);

            List<SearchResult> chunks = [];

            string answer;
            Guid documentId;

            if (request.File is not null)
            {
                (answer, documentId) = await ProcessFileAsync(request, conversation.Id, lawyerId);
                conversation.ConversationMode = ConversationMode.CurrentDocument;
                conversation.CurrentDocumentId = documentId;
            }
            else
            {
                (answer, chunks) = await ProcessQuestionAsync(request, conversation, lawyerId);
            }

            await SaveAssistantMessage(conversation.Id, answer);

            await _repository.SaveChangesAsync();

            await transaction.CommitAsync();

            return Success(new AskQuestionResponse(conversation.Id, answer, BuildSources(chunks)));
        }
        catch
        {
            await transaction.RollbackAsync();

            return BadRequest<AskQuestionResponse>("فشل في الرد. برجاء المحاولة مرة اخري");
        }
    }
    #endregion

    #region Conversation

    private async Task<ConversationLawyerAI> GetOrCreateConversation(
        AskQuestionChatLawyerAIQuery request, Guid lawyerId)
    {
        if (request.ConversationId.HasValue)
        {
            var conversation = await _repository
                .ConversationLawyerAIRepository
                .GetByIdAsync(request.ConversationId.Value);

            if (conversation is null)
                throw new Exception("Conversation not found");

            if (string.IsNullOrWhiteSpace(conversation.Title))
                conversation.Title = CreateConversationTitle(request.Question);

            return conversation;
        }

        var newConversation = new ConversationLawyerAI(
            lawyerId,
            CreateConversationTitle(request.Question));

        await _repository
            .ConversationLawyerAIRepository
            .AddAsync(newConversation);

        return newConversation;
    }

    private static string CreateConversationTitle(string question)
    {
        return question.Length > 60
            ? question[..60]
            : question;
    }

    #endregion

    #region File

    private async Task<(string answer, Guid documentId)> ProcessFileAsync(
        AskQuestionChatLawyerAIQuery request, Guid conversationId, Guid lawyerId)
    {
        var documentId = Guid.NewGuid();

        var uploadPath = $"Uploads/{lawyerId}";

        await using var stream = request.File!.OpenReadStream();

        var storedFile = await _mediator.Send(new SaveFileCommand(
            stream,
            request.File.FileName,
            request.File.ContentType,
            uploadPath));

        await _mediator.Send(new UploadLawFileToQdrantCommand(
            CollectionType.Lawyer,
            documentId,
            null,
            null,
            lawyerId,
            null,
            null,
            storedFile.FileName,
            storedFile.FilePath,
            storedFile.Extension));

        await SaveUserMessage(
            documentId,
            conversationId,
            request.Question,
            MessageType.File,
            storedFile.FilePath);

        var ans = "تمت معالجة ملفك بنجاح\nكيف اقدر اساعدك؟";
        return (ans, documentId);
    }

    #endregion

    #region Question

    private async Task<(string Answer, List<SearchResult> Chunks)> ProcessQuestionAsync(
        AskQuestionChatLawyerAIQuery request, ConversationLawyerAI conversation, Guid lawyerId)
    {
        var documentId = Guid.NewGuid();

        await SaveUserMessage(
            documentId,
            conversation.Id,
            request.Question,
            MessageType.Text,
            string.Empty);

        var history = await _repository
            .ConversationLawyerAIMessageRepository
            .GetLastMessagesAsync(conversation.Id, 5);

        var chunks = (await _aiManager.QdrantSearchService.SearchAsync(
            BuildSearchRequest(lawyerId, conversation.ConversationMode, conversation.CurrentDocumentId),
            request.Question))
            .ToList();

        var prompt = await _aiManager.PromptBuilder.BuildPrompt(
            history,
            request.Question,
            chunks);

        var answer = await _aiManager.ChatService.AskAsync(prompt);

        return (answer, chunks);
    }

    #endregion

    #region Messages

    private async Task SaveUserMessage(
        Guid id, Guid conversationId, string content, MessageType type, string filePath)
    {
        await _repository
            .ConversationLawyerAIMessageRepository
            .AddAsync(new ConversationLawyerAIMessage(
                id,
                conversationId,
                MessageRole.User,
                content, type, filePath));
    }

    private async Task SaveAssistantMessage(Guid conversationId, string answer)
    {
        await _repository
            .ConversationLawyerAIMessageRepository
            .AddAsync(new ConversationLawyerAIMessage(
                Guid.NewGuid(),
                conversationId,
                MessageRole.Assistant,
                answer,
                MessageType.Text, string.Empty));
    }

    #endregion

    #region Search

    private static SearchRequestDTO BuildSearchRequest(
     Guid lawyerId, ConversationMode mode, Guid? documentId)
    {
        var collections = new List<CollectionSearchDTO>();
        var lawyerFilters = new List<FilterItemDTO>
        {
            new()
            {
                Key = PayloadKeys.LawyerId,
                Value = lawyerId.ToString()
            }
        };

        if (mode == ConversationMode.CurrentDocument && documentId.HasValue)
        {
            lawyerFilters.Add(new FilterItemDTO
            {
                Key = PayloadKeys.DocumentId,
                Value = documentId.Value.ToString()
            });
        }

        if (mode == ConversationMode.Global)
        {
            collections.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin
            });
        }
        collections.Add(new CollectionSearchDTO
        {
            CollectionName = QdrantCollections.Lawyer,
            Filter = QdrantFilterBuilder.Build(lawyerFilters)
        });
        return new SearchRequestDTO
        {
            TopKPerSection = 8,

            Collections = collections
        };
    }

    private static List<SourceResponse> BuildSources(IEnumerable<SearchResult> chunks)
    {
        return chunks
            .Select(x => new SourceResponse(
                x.DocumentId, x.SourceFile, x.ChunkIndex, x.Score))
            .ToList();
    }

    #endregion
}