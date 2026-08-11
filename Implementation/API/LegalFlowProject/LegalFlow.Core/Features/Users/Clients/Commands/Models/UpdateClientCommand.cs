using LegalFlow.Core.Features.Users.Clients.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Models
{
    public class UpdateClientCommand : IRequest<Response<ClientResponse>>
    {
        public string Name { get; set; } = string.Empty;
        public string? NationalId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Occupation { get; set; }
        public string? Employer { get; set; }
        public string? MaritalStatus { get; set; }
        public string? PreferredContact { get; set; }
        public string? Notes { get; set; }
        public string? ImageUrl { get; set; }
    }
}
