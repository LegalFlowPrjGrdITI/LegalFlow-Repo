using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Core.Features.AI.Chat.DocumentImprovement.Command.Models;


public class ImproveDocumentSectionsQuery : IRequest<Response<DocumentImprovementResponseDTO>>
{
    public List<DocumentSectionDTO> Sections { get; set; } = new();
    public List<FilterItemDTO> Filters { get; set; } = new();
    public int TopKPerSection { get; set; } = 3;
}