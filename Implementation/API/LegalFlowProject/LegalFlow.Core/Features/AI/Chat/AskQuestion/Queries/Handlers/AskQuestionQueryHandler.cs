using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

namespace LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Handlers;

public class AskQuestionQueryHandler : ResponseHandler,
 IRequestHandler<AskQuestionQuery, Response<AskQuestionResponse>>
{
    private readonly IAIManager _aiManager;
    private readonly IMediator _mediator;
    private readonly IRepositoryManager _repository;

    public AskQuestionQueryHandler(
          IStringLocalizer<SharedResources> stringLocalizer,
          IAIManager aiManager,
          IRepositoryManager repository,
          IMediator mediator) : base(stringLocalizer)
    {
        _aiManager = aiManager;
        _repository = repository;
        _mediator = mediator;
    }
    // lawyer send question for chat ai 
    public async Task<Response<AskQuestionResponse>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
    {
        await using var transaction = await _repository.BeginTransactionAsync();

        try
        {
            var userId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var documentId = Guid.NewGuid();
            var messageType = request.File is null
                ? MessageType.Text
                : MessageType.File;

            #region Get Or Create Conversation

            ConversationLawyerAI conversation;

            if (request.ConversationId.HasValue)
            {
                conversation = await _repository
                    .ConversationLawyerAIRepository
                    .GetByIdAsync(request.ConversationId.Value);

                if (conversation is null)
                    return BadRequest<AskQuestionResponse>("Conversation not found.");

                if (string.IsNullOrWhiteSpace(conversation.Title))
                {
                    conversation.Title = request.Question.Length > 60
                        ? request.Question[..60]
                        : request.Question;
                }
            }
            else
            {
                var title = request.Question.Length > 60
                    ? request.Question[..60]
                    : request.Question;

                conversation = new ConversationLawyerAI(userId, title);

                await _repository
                    .ConversationLawyerAIRepository
                    .AddAsync(conversation);
            }

            #endregion

            string filePath = string.Empty;
            string answer;
            List<SearchResult> chunks = new();

            #region File Processing

            if (request.File is not null)
            {
                string extension = Path.GetExtension(request.File?.FileName ?? string.Empty);

                string uploadPath = $"Uploads/{userId}";
                await using var stream = request.File?.OpenReadStream();
                // save file in wwwroote
                var storedFile = await _mediator.Send(new SaveFileCommand(
                    stream,
                    request.File.FileName,
                    request.File.ContentType,
                    uploadPath));

                // upload and store file as vector in qdrant
                await _mediator.Send(
                      new UploadLawFileToQdrantCommand(
                      CollectionType.Lawyer,
                      documentId,
                      null,
                      null,
                      null,   // LawyerId
                      null,   // CaseId
                      null,   // ConsultationId
                      storedFile.FileName,
                      storedFile.FilePath,
                      storedFile.Extension
                      ));


                //save message in database
                await _repository
                    .ConversationLawyerAIMessageRepository
                    .AddAsync(new ConversationLawyerAIMessage(documentId,
                        conversation.Id, MessageRole.User,
                        request.Question, MessageType.File, storedFile.FilePath));

                answer = "تمت معالجة ملفك بنجاح\nكيف اقدر اساعدك؟";
            }

            #endregion

            #region Text Processing
            else
            {
                await _repository
                    .ConversationLawyerAIMessageRepository
                    .AddAsync(new ConversationLawyerAIMessage(documentId,
                        conversation.Id,
                        MessageRole.User,
                        request.Question,
                        MessageType.Text,
                        string.Empty));

                var history = await _repository
                    .ConversationLawyerAIMessageRepository
                    .GetLastMessagesAsync(conversation.Id, 10);

                var qdrantFilter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                {
                    new FilterItemDTO
                    {
                      Key= "collectionName",
                      Value = userId.ToString()
                    }
                });



                // Vector Search
                var searches = new List<CollectionSearchDTO>
                            {
                                new()
                                {
                                    CollectionName = QdrantCollections.Admin,
                                    Filter = null
                                },
                                new()
                                {
                                    CollectionName = QdrantCollections.Lawyer,
                                    Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                                    {
                                        new()
                                        {
                                            Key = PayloadKeys.LawyerId,
                                            Value = userId.ToString()
                                        }
                                    })
                                }
                            };
                var searchRequest = new SearchRequestDTO
                {
                    Vector = null,
                    TopKPerSection = 5,
                    Collections = searches
                };

                chunks = (await _aiManager.QdrantSearchService
                    .SearchAsync(searchRequest, request.Question))
                    .ToList();

                var prompt = await _aiManager.PromptBuilder.BuildPrompt(
                    history,
                    request.Question,
                    chunks);

                answer = await _aiManager.ChatService.AskAsync(prompt);
            }

            #endregion

            await _repository
                .ConversationLawyerAIMessageRepository
                .AddAsync(new ConversationLawyerAIMessage(Guid.NewGuid(),
                    conversation.Id,
                    MessageRole.Assistant,
                    answer,
                    MessageType.Text,
                    string.Empty));

            await _repository.SaveChangesAsync();
            await transaction.CommitAsync();

            var sources = chunks
                .Select(x => new SourceResponse(
                    x.DocumentId, x.SourceFile, x.ChunkIndex, x.Score))
                .ToList();

            return Success(new AskQuestionResponse(
                conversation.Id,
                answer,
                sources));
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            return BadRequest<AskQuestionResponse>("فشل في الرد. برجاء المحاولة مرة اخري");
        }
    }
}
