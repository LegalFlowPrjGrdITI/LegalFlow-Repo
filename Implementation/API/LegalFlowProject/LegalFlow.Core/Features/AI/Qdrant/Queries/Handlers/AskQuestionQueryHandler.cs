
namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Handlers;

public class AskQuestionQueryHandler : ResponseHandler,
    IRequestHandler<AskQuestionQuery, Response<string>>
{
    #region Fileds
    private readonly IMediator _mediator;
    private readonly IRepositoryManager _repositoryManager;
    #endregion
    #region Constructors
    public AskQuestionQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
    IMediator mediator,
    IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _mediator = mediator;
        _repositoryManager = repositoryManager;
    }


    #endregion
    #region Handle Functions
    public async Task<Response<string>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
    {
        var embeddingOpenAI =
            await _repositoryManager.Embedding.GetEmbeddingsAsync(request.Question);

        //var chunks = await _qdrant.SearchAsync(embeddingOpenAI);
        var chunks = await _repositoryManager.QdrantIndexer.SearchAsync(embeddingOpenAI, 200);

        var prompt = await _mediator.Send(new PromptBuilderCommand(request.Question, chunks));

        var answer = await _mediator.Send(new AskChatCommand(prompt));

        return Success(answer);
    }

    #endregion

}