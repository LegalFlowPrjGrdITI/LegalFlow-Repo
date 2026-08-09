using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Results
{
    public class GetAdminUsersStatisticsResponse
    {
        public int TotalUsers { get; set; }

        public int LawyersCount { get; set; }

        public int ClientsCount { get; set; }

        public int NewUsersCount { get; set; }
    }
}
