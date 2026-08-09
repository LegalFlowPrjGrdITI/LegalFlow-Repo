using LegalFlow.Core.Features.Admin.Users.Results;
using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUsersPaginationQuery
: IRequest<PaginatedResult<GetAdminUsersPaginationResponse>>
    {

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;


        public string? Search { get; set; }


        public string? Status { get; set; }


        public string? Role { get; set; }

    }
}
