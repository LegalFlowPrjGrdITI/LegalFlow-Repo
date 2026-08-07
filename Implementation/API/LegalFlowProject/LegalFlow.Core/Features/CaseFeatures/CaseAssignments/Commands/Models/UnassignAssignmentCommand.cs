using System;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models
{
    public class UnassignAssignmentCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public UnassignAssignmentCommand(Guid id) => Id = id;
    }
}
