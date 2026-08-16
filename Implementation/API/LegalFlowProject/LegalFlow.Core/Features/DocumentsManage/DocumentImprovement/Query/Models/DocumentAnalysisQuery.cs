using LegalFlow.Application.Common.Behaviors;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

public class DocumentAnalysisQuery : IRequest<Response<DocumentAnalysisResultDTO>>, IDocumentAnalysisRequest
{
    public IFormFile? FormFile { get; set; }
    public string LawyerPrompt { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
}