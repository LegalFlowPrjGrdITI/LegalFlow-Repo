using LegalFlow.Entities.Enums.Chats;

namespace LegalFlow.Entities.Models;

public class ConsultationFee : BaseEntity
{
    public ConsultationType Type { get; set; }   // written / call / meeting / video
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }

    public Guid LawyerId { get; set; }
    public Lawyer Lawyer { get; set; } = null!;
}