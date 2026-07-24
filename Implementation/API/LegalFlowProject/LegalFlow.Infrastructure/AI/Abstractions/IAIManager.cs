namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IAIManager
{
    IEmbedding Embedding { get; }
    IQdrantIndexer QdrantIndexer { get; }
    IPromptBuilder PromptBuilder { get; }
    IChatService ChatService { get; }
    ITextCleaner TextCleaner { get; }
    IFileStorage FileStorage { get; }
    IExportDocumentService ExportDocumentService { get; }
    ILLModel LLModel { get; }
    IQdrantSearchService QdrantSearchService { get; }
}
