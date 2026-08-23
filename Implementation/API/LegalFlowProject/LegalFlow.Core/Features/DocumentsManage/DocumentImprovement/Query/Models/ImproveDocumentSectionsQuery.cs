using LegalFlow.Core.Common.Behaviors;
namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

public class ImproveDocumentSectionsQuery : IRequest<Response<DocumentImprovementResponseDTO>>, IAiRequest
{
    public List<DocumentSectionDTO> Sections { get; set; } = new();
    public List<FilterItemDTO> Filters { get; set; } = new();
    public int TopKPerSection { get; set; } = 3;
    public Guid CategroyId { get; set; }
}