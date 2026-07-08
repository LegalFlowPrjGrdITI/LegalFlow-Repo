using LegalFlow.Entities.Models.Case;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Users
{
    public class Client:User
    {
        public string NationalId { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PreferredContact { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // ===== Relationships =====

        // Client 1---M CaseAssignment ("Has")
        public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

        // Client 1---M Review ("Makes")
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        // Client 1---M Consultation ("Makes")
        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

        // Client 1---M Conversation ("Makes")
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    }
}
