using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models
{
    public class DeleteCaseCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public DeleteCaseCommand(Guid id)
        {
            Id = id;
        }
    }
}
