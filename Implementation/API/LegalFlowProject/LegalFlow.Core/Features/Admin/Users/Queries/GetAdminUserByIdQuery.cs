using LegalFlow.Core.Features.Admin.Users.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUserByIdQuery
    : IRequest<Response<GetAdminUserByIdResponse>>
    {
        public string Id { get; set; }

        public GetAdminUserByIdQuery(string id)
        {
            Id = id;
        }
    }
}
