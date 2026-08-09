namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;

public record AddDocumentByLawyerRequest
{
    public Guid CategoryId { get; set; }
    public Guid CaseId { get; set; }
    public string FileName { get; set; }
    public bool IsConfidential { get; set; }
    public IFormFile FormFile { get; set; }
}
