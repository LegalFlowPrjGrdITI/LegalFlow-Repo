using LegalFlow.Entities.Models.Auth.LegalFlow.Domain.Entities;
using LegalFlow.Entities.Models.Case;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Users
{
    public class Lawyer :User
    {
        public string OfficeName { get; set; } = string.Empty;
        public string BarNumber { get; set; } = string.Empty;
        public bool Availability { get; set; } = true;
        public decimal Rate { get; set; }
        public int ExperienceYears { get; set; }
        public string? Bio { get; set; }
        public string? Qualifications { get; set; }

        // ===== Relationships =====

        // Lawyer M---M Specialization ("Has")
        public ICollection<LawyerSpecialization> LawyerSpecializations { get; set; } = new List<LawyerSpecialization>();

        // Lawyer 1---M CaseAssignment ("Manage")
        public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

        // Lawyer 1---M Review ("has")
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
