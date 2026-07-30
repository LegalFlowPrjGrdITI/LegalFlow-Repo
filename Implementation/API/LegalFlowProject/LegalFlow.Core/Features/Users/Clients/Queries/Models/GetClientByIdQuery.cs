using LegalFlow.Core.Features.Users.Clients.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Users.Clients.Queries.Models
{
    public class GetClientByIdQuery : IRequest<Response<ClientResponse>>
    {
        public Guid Id { get; set; }
        public GetClientByIdQuery(Guid id) => Id = id;
    }
}
