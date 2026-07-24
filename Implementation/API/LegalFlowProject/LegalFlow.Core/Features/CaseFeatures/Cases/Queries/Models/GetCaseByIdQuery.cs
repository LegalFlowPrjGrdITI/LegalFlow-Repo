using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models
{
    public class GetCaseByIdQuery : IRequest<Response<CaseResponse>>
    {
        public Guid Id { get; set; }
        public GetCaseByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
