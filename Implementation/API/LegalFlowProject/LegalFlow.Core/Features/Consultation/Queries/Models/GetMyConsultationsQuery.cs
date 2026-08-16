using LegalFlow.Entities.Enums;


namespace LegalFlow.Core.Features.Consultations.Queries.Models;

public class GetMyConsultationsQuery : IRequest<Response<PagedResult<ConsultationResponse>>>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ConsultationResponse
{
    public Guid Id { get; set; }
    public ConsultationType Type { get; set; }
    public ConsultationStatus Status { get; set; }
    public decimal Price { get; set; }
    public DateTime? PreferredDate { get; set; }
    public string OtherPartyName { get; set; } = string.Empty;
    public string? LawyerNotes { get; set; }
    public string? Description { get; set; }
    public Guid LawyerId { get; set; }
}