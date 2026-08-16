using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Cases.Results
{
    public class LawyerDashboardCaseResponse
    {
        public Guid Id { get; set; }

        public string Number { get; set; }

        public string? ClientName { get; set; }

        public string Type { get; set; }

        public int Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
