using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Response;
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Models;
using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Entities.Enums.Conversations;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using LegalFlow.Infrastructure.AI.Qdrant.QdrantFilters;
using LegalFlow.Infrastructure.AI.Results;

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

    //public async Task<Response<AskQuestionResponse>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
    //{
    //    var trans = await _repository.BeginTransactionAsync();
    //    try
    //    {

    //        var userId = (await _mediator.Send(new GetUserIdQuery())).Data;
    //        MessageType messageType = (request.File is null) ? MessageType.Text : MessageType.File;

    //        //get or create conversation
    //        ConversationLawyerAI conversation;
    //        if (request.ConversationId.HasValue)
    //        {
    //            conversation = await _repository.ConversationLawyerAIRepository
    //                .GetByIdAsync(request.ConversationId.Value);

    //            if (conversation is null)
    //                return BadRequest<AskQuestionResponse>("Conversation not found.");

    //            if (string.IsNullOrWhiteSpace(conversation.Title))
    //            {
    //                conversation.Title = request.Question.Length > 60
    //                    ? request.Question[..60]
    //                    : request.Question;
    //            }
    //        }
    //        else
    //        {
    //            var title = request.Question.Length > 60
    //                ? request.Question[..60] : request.Question;

    //            conversation = new ConversationLawyerAI(userId, title);

    //            conversation.Id = Guid.NewGuid();
    //            await _repository.ConversationLawyerAIRepository.AddAsync(conversation);
    //        }

    //        // add user question 
    //        await _repository.ConversationLawyerAIMessageRepository.AddAsync(
    //            new ConversationLawyerAIMessage(conversation.Id, MessageRole.User, request.Question, messageType, ""));

    //        // fetch hostory message to add in prompt 
    //        var history = await _repository
    //                .ConversationLawyerAIMessageRepository
    //                .GetLastMessagesAsync(conversation.Id, 10);

    //        // search inm qdrant
    //        var chunks = await _aiManager.QdrantSearchService
    //            .SearchAsync(request.Question);

    //        // build prompt
    //        var prompt = await _aiManager.PromptBuilder
    //            .BuildPrompt(history, request.Question, chunks);

    //        // ask qestion and return with answer
    //        var answer = await _aiManager.ChatService.AskAsync(prompt);

    //        // add ai question 
    //        await _repository.ConversationLawyerAIMessageRepository.AddAsync(
    //            new ConversationLawyerAIMessage(conversation.Id, MessageRole.Assistant, answer, messageType, ""));

    //        await _repository.SaveChangesAsync();
    //        await trans.CommitAsync();
    //        var sources = chunks
    //            .Select(x => new SourceResponse(x.DocumentId, x.SourceFile, x.ChunkIndex, x.Score))
    //            .ToList();

    //        return Success(new AskQuestionResponse(conversation.Id, answer, sources));

    //    }
    //    catch (Exception)
    //    {
    //        await trans.RollbackAsync();
    //        return BadRequest<AskQuestionResponse>("Failed To Send Qestion");
    //    }
    //}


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
                        request.File.FileName, storedFile.FilePath,
                        extension, userId.ToString(), "", documentId.ToString()));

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

                var search = new SearchRequestDTO
                {
                    CollectionNames = new List<string>
                    {
                        QdrantCollections.LegalDocuments,userId.ToString(),
                    },
                    QdrantFilter = qdrantFilter,
                    TopKPerSection = 5,
                    Vector = null
                };
                chunks = (await _aiManager.QdrantSearchService
                    .SearchAsync(search, request.Question))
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
                    x.DocumentId,
                    x.SourceFile,
                    x.ChunkIndex,
                    x.Score))
                .ToList();

            return Success(new AskQuestionResponse(
                conversation.Id,
                answer,
                sources));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            //return BadRequest<AskQuestionResponse>("فشل في الرد. برجاء المحاولة مرة اخري");
            return BadRequest<AskQuestionResponse>(ex.Message);
        }
    }
}

