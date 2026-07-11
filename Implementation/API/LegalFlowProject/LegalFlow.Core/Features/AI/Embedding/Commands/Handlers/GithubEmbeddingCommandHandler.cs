//using LegalFlow.Core.Features.AI.Embedding.Commands.Models;
//using System.Net.Http.Headers;
//using System.Text;

//namespace LegalFlow.Core.Features.AI.Embedding.Commands.Handlers;

//public class GithubEmbeddingCommandHandler :
//    ResponseHandler,
//    IRequestHandler<CreateGithubEmbeddingCommand, float[]>
//{
//    #region Fileds
//    private readonly HttpClient _httpClient;
//    private readonly GitHubModelsSettings _settings;

//    #endregion
//    #region Constructors
//    public GithubEmbeddingCommandHandler(
//        IStringLocalizer<SharedResources> stringLocalizer,
//         HttpClient httpClient,
//        IOptions<GitHubModelsSettings> options) : base(stringLocalizer)
//    {
//        _httpClient = httpClient;
//        _settings = options.Value;
//    }


//    #endregion
//    #region Handle Functions
//    public async Task<float[]> Handle(CreateGithubEmbeddingCommand request, CancellationToken cancellationToken)
//    {
//        _httpClient.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue("Bearer", _settings.Token);

//        _httpClient.DefaultRequestHeaders.Accept.Clear();
//        _httpClient.DefaultRequestHeaders.Accept.Add(
//            new MediaTypeWithQualityHeaderValue("application/json"));

//        var requestBuild = new
//        {
//            model = _settings.EmbeddingModel,
//            input = new[] { request.Text }
//        };

//        var json = JsonSerializer.Serialize(requestBuild);

//        using var content = new StringContent(
//            json,
//            Encoding.UTF8,
//            "application/json");

//        var response = await _httpClient.PostAsync(
//            $"{_settings.Endpoint}/embeddings",
//            content);

//        response.EnsureSuccessStatusCode();

//        var responseJson = await response.Content.ReadAsStringAsync();

//        var embeddingResponse = JsonSerializer.Deserialize<EmbeddingResponse>(
//            responseJson,
//            new JsonSerializerOptions
//            {
//                PropertyNameCaseInsensitive = true
//            });

//        return embeddingResponse!.Data[0].Embedding;
//    }

//    #endregion
//}