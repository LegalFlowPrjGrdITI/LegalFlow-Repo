namespace LegalFlow.Entities.Models.DocumentModels;

public class DocumentCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
