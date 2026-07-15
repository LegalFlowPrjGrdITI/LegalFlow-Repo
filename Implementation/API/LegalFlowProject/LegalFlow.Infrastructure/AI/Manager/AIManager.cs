
using LegalFlow.Infrastructure.AI.UploadFile;
using Microsoft.AspNetCore.Hosting;
using LegalFlow.Infrastructure.AI.Export;
namespace LegalFlow.Infrastructure.AI.Manager;

public class AIManager : IAIManager
{
    private readonly Lazy<IQdrantIndexer> _qdrantIndexer;
    private readonly Lazy<IEmbedding> _embedding;
    private readonly Lazy<IPromptBuilder> _promptBuilder;
    private readonly Lazy<IChatService> _chatService;
    private readonly Lazy<ITextCleaner> _textCleaner;
    private readonly Lazy<IFileStorage> _fileStorage;
    private readonly Lazy<IExportDocumentService> _exportDocumentService;


    public AIManager(QdrantClient _client, IWebHostEnvironment webHostEnvironment, IEmbedding embedding, IOptions<OpenAISettings> options)
    {
        _qdrantIndexer = new Lazy<IQdrantIndexer>(() => new QdrantIndexer(_client));

        _promptBuilder = new Lazy<IPromptBuilder>(() => new PromptBuilder());

        _chatService = new Lazy<IChatService>(() => new OpenAIChatService(options));

        _textCleaner = new Lazy<ITextCleaner>(() => new ArabicLegalTextCleaner());

        _fileStorage = new Lazy<IFileStorage>(() => new LocalFileStorageService(webHostEnvironment));

        _embedding = new Lazy<IEmbedding>(() => embedding);

        _exportDocumentService = new Lazy<IExportDocumentService>(() => new ExportDocumentService());

    }

    public IQdrantIndexer QdrantIndexer => _qdrantIndexer.Value;
    public IEmbedding Embedding => _embedding.Value;
    public IPromptBuilder PromptBuilder => _promptBuilder.Value;
    public IChatService ChatService => _chatService.Value;
    public ITextCleaner TextCleaner => _textCleaner.Value;
    public IFileStorage FileStorage => _fileStorage.Value;
    public IExportDocumentService ExportDocumentService => _exportDocumentService.Value;



}