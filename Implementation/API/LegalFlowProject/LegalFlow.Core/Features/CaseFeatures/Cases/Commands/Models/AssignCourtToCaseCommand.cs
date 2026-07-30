namespace LegalFlow.Core.Features.Cases.Commands.Models
{
    public class AssignCourtToCaseCommand : IRequest<Response<string>>
    {
        public Guid CaseId { get; set; }
        public Guid CourtId { get; set; }

        public AssignCourtToCaseCommand(Guid caseId, Guid courtId)
        {
            CaseId = caseId;
            CourtId = courtId;
        }
    }
}