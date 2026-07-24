using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models
{
    public class UpdateCaseStatusCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public CaseStatus Status { get; set; }
        public UpdateCaseStatusCommand(Guid id, CaseStatus status)
        {
            Id = id;
            Status = status;
        }
    }
}