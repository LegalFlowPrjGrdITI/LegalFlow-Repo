using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Models;
using LegalFlow.Core.Features.AI.Chat.AskQuestion.Queries.Response;
using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;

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

    public async Task<Response<AskQuestionResponse>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
    {
        var userId = (await _mediator.Send(new GetUserIdQuery())).Data;

        ConversationLawyerAI conversation;
        if (request.ConversationId.HasValue)
        {
            conversation = await _repository.ConversationLawyerAIRepository
                .GetByIdAsync(request.ConversationId.Value);

            if (conversation is null)
                return BadRequest<AskQuestionResponse>("Conversation not found.");
        }
        else
        {
            var title = request.Question.Length > 60
                ? request.Question[..60] : request.Question;

            conversation = new ConversationLawyerAI(userId, title);

            conversation.Id = Guid.NewGuid();
            await _repository.ConversationLawyerAIRepository.AddAsync(conversation);
        }

        await _repository.ConversationLawyerAIMessageRepository.AddAsync(
            new ConversationLawyerAIMessage(
                conversation.Id,
                MessageRole.User,
                request.Question));

        var history = await _repository
                .ConversationLawyerAIMessageRepository
                .GetLastMessagesAsync(conversation.Id, 10);

        var chunks = await _aiManager.QdrantSearchService
            .SearchAsync(request.Question);

        var prompt = await _aiManager.PromptBuilder
            .BuildPrompt(history, request.Question, chunks);

        var answer = await _aiManager.ChatService
            .AskAsync(prompt);

        await _repository.ConversationLawyerAIMessageRepository.AddAsync(
            new ConversationLawyerAIMessage(
                conversation.Id,
                MessageRole.Assistant, answer));

        await _repository.SaveChangesAsync();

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

}