
namespace LegalFlow.Core.Features.Documents.Queries.Results
{
    public class DocumentResponse
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long Size { get; set; }
        public Guid? DocumentCategoryId { get; set; }
        public string? DocumentCategoryName { get; set; }
        public bool IsConfidential { get; set; }
        public Guid UploadedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
