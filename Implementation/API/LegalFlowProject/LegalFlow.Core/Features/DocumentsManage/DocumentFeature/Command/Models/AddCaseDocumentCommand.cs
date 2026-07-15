
namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Models
{
    public class AddCaseDocumentCommand : IRequest<Response<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>>
    {
        public Guid CaseId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long Size { get; set; }
        public Guid? DocumentCategoryId { get; set; }
        public bool IsConfidential { get; set; }
    }
}
