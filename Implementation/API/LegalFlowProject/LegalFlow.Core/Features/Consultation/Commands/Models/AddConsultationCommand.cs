

namespace LegalFlow.Core.Features.Consultations.Commands.Models;

public class AddConsultationCommand : IRequest<Response<Guid>>
{
    public Guid LawyerId { get; set; }
    public ConsultationType Type { get; set; }
    public string? Description { get; set; }
    public DateTime? PreferredDate { get; set; }
    public Guid? CaseId { get; set; }

    // Contact Info
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public List<IFormFile>? Attachments { get; set; }
}