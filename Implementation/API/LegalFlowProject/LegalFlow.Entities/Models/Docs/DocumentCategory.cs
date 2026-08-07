namespace LegalFlow.Entities.Models.Docs;

public class DocumentCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string StorageFolder { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
