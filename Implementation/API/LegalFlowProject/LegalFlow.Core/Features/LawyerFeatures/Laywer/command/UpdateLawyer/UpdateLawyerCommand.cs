using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Laywer.command.UpdateLawyer
{
    public class UpdateLawyerCommand: IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string image { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

       public string? BarNumber { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public string Baio { get; set; } = string.Empty;

        public string? OfficeName { get; set; } = string.Empty;

        public string? Govern { get; set; } = string.Empty;

        public string OfficeAddress { get; set; } = string.Empty;   

        public string? OfficePhone { get; set; } = string.Empty;

        public List<Guid> Specialties { get; set; } = new List<Guid>();

        public List<workingHourResponse> WorkingHours { get; set; } = new List<workingHourResponse>();

        public List<qualificationResponse> Qualification { get; set; } = new List<qualificationResponse>();

    }
}
