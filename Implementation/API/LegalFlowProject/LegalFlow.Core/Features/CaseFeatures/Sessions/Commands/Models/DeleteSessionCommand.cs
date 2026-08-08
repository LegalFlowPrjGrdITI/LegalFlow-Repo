using System;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models
{
    public class DeleteSessionCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }

        public DeleteSessionCommand(Guid id)
        {
            Id = id;
        }
    }
}
