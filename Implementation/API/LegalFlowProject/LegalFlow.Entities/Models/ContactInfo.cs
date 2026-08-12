namespace LegalFlow.Entities.Models;

public class ContactInfo : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    public Guid ConsultationId { get; set; }
    public Consultation Consultation { get; set; } = null!;
}