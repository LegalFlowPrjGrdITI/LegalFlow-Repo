using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Models
{
    public class GetCasePartiesQuery : IRequest<Response<List<CasePartyResponse>>>
    {
        public Guid CaseId { get; set; }
        public GetCasePartiesQuery(Guid caseId) => CaseId = caseId;
    }

    public class CasePartyResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
