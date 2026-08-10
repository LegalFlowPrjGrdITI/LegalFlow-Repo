    using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.query.GetLawyerById
{

    public class LawyerWorkingHoursResponse
    {
        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public bool IsWorking { get; set; }
    }

    public class  lawyerReviewResp
    {
        
    }

    internal class GetLawyerByIdResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public Boolean available { get; set; } = false;

        public string? BarNumber { get; set; }= string.Empty;

        public int? ExperienceYears { get; set; }

        public string Baio { get; set; } = string.Empty;

        public string? OfficeName { get; set; } = string.Empty;

        public string? Govern { get; set; } = string.Empty;

        public string? OfficeAddress { get; set; } = string.Empty;

        public string? OfficePhone { get; set; } = string.Empty;

        public List<Guid> Specialties { get; set; } = new List<Guid>();
        public List<qualificationResponse> qualificationResp { get; set; } = new List<qualificationResponse>();

        public List<LawyerWorkingHoursResponse> LawyerWorkingHoursResponse { get; set; } = new List<LawyerWorkingHoursResponse>();




    }
}
