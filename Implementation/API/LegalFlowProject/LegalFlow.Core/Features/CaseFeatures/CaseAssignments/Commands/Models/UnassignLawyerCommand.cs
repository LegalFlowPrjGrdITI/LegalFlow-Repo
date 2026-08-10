

namespace LegalFlow.Core.Features.CaseAssignments.Commands.Models;

public class UnassignLawyerCommand : IRequest<Response<string>>
{
    public Guid CaseId { get; set; }
    public Guid LawyerId { get; set; }
}