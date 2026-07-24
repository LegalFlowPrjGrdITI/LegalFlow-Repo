using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models
{
    public class AssignClientCommand : IRequest<Response<string>>
    {
        public Guid CaseId { get; set; }
        public Guid ClientId { get; set; }
        //public bool IsExistingClientOfMine { get; set; }  
    }
}
