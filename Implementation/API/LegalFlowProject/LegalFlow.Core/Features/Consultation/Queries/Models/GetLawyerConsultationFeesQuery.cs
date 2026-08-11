
namespace LegalFlow.Core.Features.Consultations.Queries.Models;

public class GetLawyerConsultationFeesQuery : IRequest<Response<List<ConsultationFeeResponse>>>
{
    public Guid LawyerId { get; set; }

    public GetLawyerConsultationFeesQuery(Guid lawyerId)
    {
        LawyerId = lawyerId;
    }
}

public class ConsultationFeeResponse
{
    public ConsultationType Type { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
}