
namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Handlers;

public class AskQuestionQueryHandler : ResponseHandler,
    IRequestHandler<AskQuestionQuery, Response<string>>
{
    #region Fileds
    private readonly IMediator _mediator;
    #endregion
    #region Constructors
    public AskQuestionQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
    IMediator mediator) : base(stringLocalizer)
    {
        _mediator = mediator;
    }


    #endregion
    #region Handle Functions
    public async Task<Response<string>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
    {
        var embeddingOpenAI = await _mediator.Send(new CreateOpenAIEmbeddingCommand(request.Question));
        //var embedding = await _mediator.Send(new CreateGithubEmbeddingCommand(request.Question));

        //var chunks = await _qdrant.SearchAsync(embeddingOpenAI);
        var chunks = await _mediator.Send(new SearchByVectorAndLimitQuery(embeddingOpenAI));

        var prompt = await _mediator.Send(new PromptBuilderCommand(request.Question, chunks));

        var answer = await _mediator.Send(new AskChatCommand(prompt));

        return Success(answer);
    }

    #endregion

}