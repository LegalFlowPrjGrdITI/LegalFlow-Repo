//namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Handlers;

//public class AskQuestionQueryHandler : ResponseHandler,
//    IRequestHandler<AskQuestionQuery, Response<string>>
//{
//    #region Fileds
//    private readonly IAIManager _aIManager;
//    #endregion

//    #region Constructors
//    public AskQuestionQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//            IAIManager aiManager) : base(stringLocalizer)
//    {
//        _aIManager = aiManager;
//    }
//    #endregion

//    #region Handle Functions
//    public async Task<Response<string>> Handle(AskQuestionQuery request, CancellationToken cancellationToken)
//    {
//        var embeddingOpenAI = await _aIManager.Embedding.GetEmbeddingsAsync(request.Question);

//        var chunks = await _aIManager.QdrantIndexer.SearchAsync(embeddingOpenAI, 20);

//        var prompt = await _aIManager.PromptBuilder.BuildPrompt(request.Question, chunks);

//        var answer = await _aIManager.ChatService.AskAsync(prompt);

//        return Success(answer);
//    }

//    #endregion

//}