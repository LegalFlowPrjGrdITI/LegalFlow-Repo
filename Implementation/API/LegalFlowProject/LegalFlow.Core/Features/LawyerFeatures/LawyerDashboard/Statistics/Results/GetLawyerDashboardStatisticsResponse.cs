using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Statistics.Results
{
    public class GetLawyerDashboardStatisticsResponse
    {
        public int ActiveCasesCount { get; set; }

        public int WonCasesCount { get; set; }

        public int UpcomingSessionsCount { get; set; }

        public int NewDocumentsCount { get; set; }
    }
}
