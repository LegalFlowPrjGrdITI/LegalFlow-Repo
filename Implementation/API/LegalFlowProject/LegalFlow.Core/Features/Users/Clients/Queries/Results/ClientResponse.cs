using LegalFlow.Entities.Enums.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Users.Clients.Queries.Results
{
    public class ClientResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Occupation { get; set; }
        public string? Employer { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Notes { get; set; }
        public string? PreferredContact { get; set; }
        public UserStatus Status { get; set; }
        public bool EmailConfirmed { get; set; }
        public string? ImageUrl { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
