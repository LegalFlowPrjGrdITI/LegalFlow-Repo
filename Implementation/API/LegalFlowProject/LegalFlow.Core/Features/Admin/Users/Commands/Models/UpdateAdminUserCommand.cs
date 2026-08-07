using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Commands.Models
{
    public class UpdateAdminUserCommand : IRequest<Response<string>>
    {

        public string Id { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }

    }
}
