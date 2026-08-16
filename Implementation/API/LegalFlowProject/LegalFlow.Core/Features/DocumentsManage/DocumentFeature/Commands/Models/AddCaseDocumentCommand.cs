using LegalFlow.Core.Common.Behaviors;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public class AddCaseDocumentCommand : IRequest<Response<Documents.Queries.Results.DocumentResponse>>, IFileUploadRequest
{
    public Guid CaseId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long Size { get; set; }
    public Guid? DocumentCategoryId { get; set; }
    public bool IsConfidential { get; set; }
    public long FileSizeInBytes => Size;

}
