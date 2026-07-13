using LegalFlow.Core.Features.Clients.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Clients.Queries.Models
{
    public class GetClientByIdQuery : IRequest<Response<ClientResponse>>
    {
        public Guid Id { get; set; }
        public GetClientByIdQuery(Guid id) => Id = id;
    }
}
