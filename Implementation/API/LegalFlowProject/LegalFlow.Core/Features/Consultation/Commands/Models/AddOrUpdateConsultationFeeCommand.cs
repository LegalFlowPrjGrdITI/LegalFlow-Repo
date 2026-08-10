

namespace LegalFlow.Core.Features.Consultations.Commands.Models;

public class ConsultationFeeItem
{
    public ConsultationType Type { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
}

public class AddOrUpdateConsultationFeeCommand : IRequest<Response<string>>
{
    public List<ConsultationFeeItem> Fees { get; set; } = new();
}