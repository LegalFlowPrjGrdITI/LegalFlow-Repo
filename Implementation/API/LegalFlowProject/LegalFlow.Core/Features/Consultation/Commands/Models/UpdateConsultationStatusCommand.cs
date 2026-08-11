
using LegalFlow.Entities.Enums;


namespace LegalFlow.Core.Features.Consultations.Commands.Models;

public class UpdateConsultationStatusCommand : IRequest<Response<string>>
{
    public Guid ConsultationId { get; set; }
    public ConsultationStatus Status { get; set; } // Completed, Cancelled, NoShow
}