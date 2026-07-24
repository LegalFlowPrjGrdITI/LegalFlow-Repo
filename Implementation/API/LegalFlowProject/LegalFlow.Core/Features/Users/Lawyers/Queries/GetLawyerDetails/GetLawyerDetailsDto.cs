using LegalFlow.Core.Features.Users.Lawyers.SharedDto;
using LegalFlow.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerDetails
{

   


    public class LawyerDetails 
    {
        public string Name { get; set; } = string.Empty;

        public string OfficeName { get; set; } = string.Empty;
        public string BarNumber { get; set; } = string.Empty;
        public bool Availability { get; set; } = true;//
        public decimal Rate { get; set; } //
        public int ExperienceYears { get; set; } //
        public string? Bio { get; set; } //
        public string? Qualifications { get; set; }

        // ===== Relationships =====

        // Lawyer M---M Specialization ("Has")
        public ICollection<SpecializationDto> Specializations { get; set; } = new List<SpecializationDto>();//



    }

    //public record GetLawyerDetailsDto(LawyerDetails lawyer);

}
