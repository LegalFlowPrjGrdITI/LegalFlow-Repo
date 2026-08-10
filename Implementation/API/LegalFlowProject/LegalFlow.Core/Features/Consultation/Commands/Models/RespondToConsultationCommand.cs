
namespace LegalFlow.Core.Features.Consultations.Commands.Models;

public class RespondToConsultationCommand : IRequest<Response<string>>
{
    public Guid ConsultationId { get; set; }
    public bool Approve { get; set; }
    public string? ResponseNotes { get; set; } // موعد المقابلة، رقم التليفون، أو تفاصيل المكان
}