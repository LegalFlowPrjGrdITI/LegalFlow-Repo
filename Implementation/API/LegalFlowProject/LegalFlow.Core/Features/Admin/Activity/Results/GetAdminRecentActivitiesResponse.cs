using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Activity.Results
{
    public class GetAdminRecentActivitiesResponse
    {
        public string Title { get; set; }

        public string Icon { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
