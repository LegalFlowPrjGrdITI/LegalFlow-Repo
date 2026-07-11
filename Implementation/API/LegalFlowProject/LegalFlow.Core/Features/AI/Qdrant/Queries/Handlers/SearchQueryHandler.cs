
namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Handlers;


public class SearchQueryHandler : ResponseHandler,
    IRequestHandler<SearchQuery, Response<List<SearchResult>>>
{
    #region Fileds
    private readonly IMediator _mediator;

    #endregion
    #region Constructors
    public SearchQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
         IMediator mediator) : base(stringLocalizer)
    {
        _mediator = mediator;
    }

    #endregion
    #region Handle Functions
    public async Task<Response<List<SearchResult>>> Handle(SearchQuery request, CancellationToken cancellationToken)
    {
        // 1- Create embedding for the user's question
        var vectorOpenAi = await _mediator.Send(new CreateOpenAIEmbeddingCommand(request.Question));

        // 2- Search in Qdrant
        var results = await _mediator.Send(new SearchByVectorAndLimitQuery(vectorOpenAi));

        // 3- Map results
        return Success(results.ToList());
    }
    #endregion

}