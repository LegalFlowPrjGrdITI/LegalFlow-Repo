
namespace LegalFlow.Core.Features.Documents.Queries.Results;

public class DocumentLawyerResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? DocumentCategoryName { get; set; }
    public DateTime CreatedAt { get; set; }
}
public class CaseDocumentResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Extention { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string CaseName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? DocumentCategoryName { get; set; }
    public DateTime CreatedAt { get; set; }
}
