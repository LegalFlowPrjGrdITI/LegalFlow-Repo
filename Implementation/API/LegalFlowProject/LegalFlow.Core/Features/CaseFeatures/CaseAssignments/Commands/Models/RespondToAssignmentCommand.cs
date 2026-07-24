using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models
{
    public class RespondToAssignmentCommand : IRequest<Response<string>>
    {
        public Guid AssignmentId { get; set; }
        public bool Approve { get; set; }
    }
}
