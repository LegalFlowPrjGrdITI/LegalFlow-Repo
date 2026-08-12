
using LegalFlow.Entities.Enums;


namespace LegalFlow.Core.Features.Consultations.Queries.Models;

public class GetConsultationByIdQuery : IRequest<Response<ConsultationDetailsResponse>>
{
    public Guid Id { get; set; }

    public GetConsultationByIdQuery(Guid id)
    {
        Id = id;
    }
}

public class ConsultationDetailsResponse
{
    public Guid Id { get; set; }
    public Guid LawyerId { get; set; }
    public string LawyerName { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public ConsultationType Type { get; set; }
    public ConsultationStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;

    public List<ConsultationAttachmentDto> Attachments { get; set; } = new();
    public DateTime? PreferredDate { get; set; }
    public string? PreferredTime { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public string? ResponseNotes { get; set; }

    //   ContactInfo
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
public class ConsultationAttachmentDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}