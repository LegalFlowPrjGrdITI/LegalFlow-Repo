
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Users
{
    public class Lawyer :User
    {
        public string OfficeName { get; set; } = string.Empty; 
        public string BarNumber { get; set; } = string.Empty;
        public bool Availability { get; set; } = true;//
        public decimal Rate { get; set; } //
        public int ExperienceYears { get; set; } //
        public string? Bio { get; set; } //
        public string? Qualifications { get; set; }
        public Guid? SupervisorLawyerId { get; set; }
        public Lawyer? SupervisorLawyer { get; set; }
        public ICollection<Lawyer> JuniorLawyers { get; set; } = new List<Lawyer>();

        public ICollection<Specialization> Specializations { get; set; } = new List<Specialization>();

        // ===== Relationships =====

        // Lawyer M---M Specialization ("Has")

        public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
