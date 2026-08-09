using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Sessions.Queries.Models
{
    public class GetSessionByIdQuery
    : IRequest<Response<SessionDetailsResponse>>
    {
        public Guid Id { get; set; }

        public GetSessionByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}