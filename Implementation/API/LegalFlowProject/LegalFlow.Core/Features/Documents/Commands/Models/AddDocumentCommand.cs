using LegalFlow.Core.Features.Documents.Queries.Results;

namespace LegalFlow.Core.Features.Documents.Commands.Models
{
    public class AddDocumentCommand : IRequest<Response<DocumentResponse>>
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
