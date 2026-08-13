    using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Laywer.query.GetLawyerById
{

    public class LawyerWorkingHoursResponse
    {
        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public bool IsWorking { get; set; }
    }

    public class  LawyerReviewResp
    {
        public string ClientName { get; set; }
        public decimal? Rate { get; set; } = 0;

        public DateTime CreatedAt { get; set; }
        public string? Comment { get; set; } = string.Empty;

    }

    internal class GetLawyerByIdResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public UserStatus Status { get; set; }

        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; } 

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

        public List<LawyerReviewResp> lawyerReviewResp { get; set; } = new List<LawyerReviewResp>();


    }
}
