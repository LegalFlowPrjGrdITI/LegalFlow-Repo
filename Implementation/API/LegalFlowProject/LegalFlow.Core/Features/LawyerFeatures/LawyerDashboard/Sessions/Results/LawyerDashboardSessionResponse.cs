using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Sessions.Results
{
    public class LawyerDashboardSessionResponse
    {
        public Guid Id { get; set; }

        public string Number { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public DateTime StartAt { get; set; }

        public string? Location { get; set; }

        public string? CaseNumber { get; set; }

        public string? ClientName { get; set; }
    }
}
