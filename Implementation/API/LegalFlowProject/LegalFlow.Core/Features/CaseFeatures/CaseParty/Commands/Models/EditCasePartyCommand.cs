using System;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models
{
    public class EditCasePartyCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
