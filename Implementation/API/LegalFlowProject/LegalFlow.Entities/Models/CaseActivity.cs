namespace LegalFlow.Entities.Models;

public class CaseActivity : BaseEntity
{
    public Guid CaseId { get; set; }
    public Case Case { get; set; } = null!;

    public CaseActivityType ActivityType { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    // مين عمل الحدث
    public Guid TriggeredByUserId { get; set; }
    public User TriggeredByUser { get; set; } = null!;

    // لو الحدث مرتبط بحاجة معينة
    public ReferenceType? ReferenceType { get; set; }

    public Guid? ReferenceId { get; set; }
}