
using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Handlers;


public class SearchQueryHandler : ResponseHandler,
    IRequestHandler<SearchQuery, Response<List<SearchResult>>>
{
    #region Fileds
    private readonly IMediator _mediator;
    private readonly IRepositoryManager _repositoryManager;

    #endregion
    #region Constructors
    public SearchQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
         IMediator mediator,
         IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _mediator = mediator;
        _repositoryManager = repositoryManager;
    }

    #endregion
    #region Handle Functions
    public async Task<Response<List<SearchResult>>> Handle(SearchQuery request, CancellationToken cancellationToken)
    {
        // 1- Create embedding for the user's question
        //var vectorOpenAi = await _mediator.Send(new CreateOpenAIEmbeddingCommand(request.Question));
        var vectorOpenAi = await _repositoryManager.Embedding.GetEmbeddingsAsync(request.Question);

        // 2- Search in Qdrant
        var results = await _repositoryManager.QdrantIndexer.SearchAsync(vectorOpenAi, 50);

        // 3- Map results
        return Success(results.ToList());
    }
    #endregion

}