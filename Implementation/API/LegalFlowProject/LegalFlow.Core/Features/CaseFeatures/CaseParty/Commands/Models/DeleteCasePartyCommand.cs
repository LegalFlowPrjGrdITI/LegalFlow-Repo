using System;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models
{
    public class DeleteCasePartyCommand : IRequest<Response<string>>
    {
        public DeleteCasePartyCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}
