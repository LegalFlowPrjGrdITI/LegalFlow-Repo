
using LegalFlow.Entities.Enums.Users;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Users
{
    public class Client:User
    {
        public Client()
        {
            Status = UserStatus.Active;
        }
        public string? NationalId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Occupation { get; set; }         // المهنة
        public string? Employer { get; set; }           // جهة العمل
        public string? MaritalStatus { get; set; }
        public string? Notes { get; set; }
        public string? PreferredContact { get; set; }

        // مين المحامي اللي سجّل العميل ده أول مرة (مختلف عن Status اللي بقى من User)
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }

         public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

         }
}
