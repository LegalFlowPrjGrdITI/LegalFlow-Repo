using OpenAI.Embeddings;

namespace LegalFlow.Core.Features.AI.Embedding.Commands.Handlers;

public class OpenAIEmbeddingCommandHandler :
    ResponseHandler,
    IRequestHandler<CreateOpenAIEmbeddingCommand, float[]>
{
    #region Fileds
    // EmbeddingClient from OpenAI.Embeddings
    private readonly EmbeddingClient _embeddingClient;

    #endregion
    #region Constructors
    public OpenAIEmbeddingCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IOptions<OpenAISettings> options) : base(stringLocalizer)
    {
        var settings = options.Value;

        _embeddingClient = new EmbeddingClient(
            model: settings.EmbeddingModel,
            apiKey: settings.ApiKey);
    }


    #endregion

    #region Handle Functions
    public async Task<float[]> Handle(CreateOpenAIEmbeddingCommand request, CancellationToken cancellationToken)
    {
        OpenAIEmbedding embedding =
            await _embeddingClient.GenerateEmbeddingAsync(request.Text);

        return embedding.ToFloats().ToArray();
    }

    #endregion
}