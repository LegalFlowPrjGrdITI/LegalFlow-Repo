using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models
{
    public class AssignLawyerCommand : IRequest<Response<string>>
    {
        public Guid CaseId { get; set; }
        public Guid LawyerId { get; set; }
        public string? Notes { get; set; }
    }
}
