using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.LawFiles.Commands.Models
{
    public class DeleteAdminLawFileCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }

        public DeleteAdminLawFileCommand(Guid id)
        {
            Id = id;
        }
    }
}
