namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models
{
    public class UploadDocumentRequest
    {
        public Guid CaseId { get; set; }
        public IFormFile File { get; set; } = null!;
        public Guid? DocumentCategoryId { get; set; }
        public bool IsConfidential { get; set; }
    }
}
