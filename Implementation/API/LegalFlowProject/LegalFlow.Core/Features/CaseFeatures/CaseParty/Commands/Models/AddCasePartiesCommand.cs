using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models
{
    public class AddCasePartiesCommand : IRequest<Response<string>>
    {
        public Guid CaseId { get; set; }
        public List<CasePartyDto> Parties { get; set; } = new();
    }
}
