using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Results
{
    public class GetAdminUsersPaginationResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? LastLogin { get; set; }

        public string Role { get; set; } = string.Empty;
    }
}
