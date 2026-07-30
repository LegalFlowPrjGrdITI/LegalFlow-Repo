

namespace LegalFlow.Entities.Models;

public class Court : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }

    public ICollection<Case> Cases { get; set; } = new List<Case>();
}
