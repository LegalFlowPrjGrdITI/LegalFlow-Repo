namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IExportDocumentService
{
    Task<byte[]> ExportPdfAsync(string documentTitle, List<ExportSection> sections);
    Task<byte[]> ExportWordAsync(string documentTitle, List<ExportSection> sections);
}
