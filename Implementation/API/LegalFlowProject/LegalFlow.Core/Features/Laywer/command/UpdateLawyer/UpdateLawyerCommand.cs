using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.command.UpdateLawyer
{
    public class UpdateLawyerCommand: IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? OfficeName { get; set; } = string.Empty;

        public string? BarNumber { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public string Baio { get; set; } = string.Empty;
    }
}
