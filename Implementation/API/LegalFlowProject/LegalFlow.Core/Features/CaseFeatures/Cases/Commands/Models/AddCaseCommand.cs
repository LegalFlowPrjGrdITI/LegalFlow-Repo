using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models
{
    public class AddCaseCommand : IRequest<Response<CaseResponse>>
    {
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? RiskLevel { get; set; }
        public Entities.Enums.CaseStatus? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Notes { get; set; }
        public string? Description { get; set; }
    }
}
