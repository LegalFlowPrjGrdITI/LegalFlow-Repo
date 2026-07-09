using LegalFlow.Entities.Models.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Case
{
    public class CaseAssignment : BaseEntity
    {
        public bool Approved { get; set; } = false;
        public string Status { get; set; } = string.Empty;
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UnassignedAt { get; set; }

        public Guid LawyerId { get; set; }
        public Lawyer Lawyer { get; set; } = null!;

        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;

        public Guid AssignedByUserId { get; set; }
        public User AssignedByUser { get; set; } = null!;
    }
}