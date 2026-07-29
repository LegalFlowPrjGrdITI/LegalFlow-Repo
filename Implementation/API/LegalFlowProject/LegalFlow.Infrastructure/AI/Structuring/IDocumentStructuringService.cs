namespace LegalFlow.Infrastructure.AI.Structuring;

public interface IDocumentStructuringService
{
    Task<DocumentJsonResult> StructureAsync(string rawText, CancellationToken cancellationToken = default);
}
