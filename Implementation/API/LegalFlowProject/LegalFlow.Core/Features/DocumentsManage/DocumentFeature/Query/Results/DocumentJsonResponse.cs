namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Query.Results;

public record DocumentJsonResponse
{
    public List<DocumentSectionDTO> Sections { get; set; } = new();
}