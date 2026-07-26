
namespace LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Results;

public class DocumentCategoryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid CreatedByUserId { get; set; }
    public bool IsByAdmin { get; set; }
}
