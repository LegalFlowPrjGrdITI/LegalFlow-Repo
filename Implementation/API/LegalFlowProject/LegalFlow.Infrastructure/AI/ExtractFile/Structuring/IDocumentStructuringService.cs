namespace LegalFlow.Infrastructure.AI.ExtractFile.Structuring;

public interface IDocumentStructuringService
{
    Task<DocumentJsonResult> StructureAsync(string rawText);
}
