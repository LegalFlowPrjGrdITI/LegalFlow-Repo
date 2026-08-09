using LegalFlow.Core.Features.Admin.Users.Results;
using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUsersStatisticsQuery : IRequest<GetAdminUsersStatisticsResponse>
    {
    }
}
