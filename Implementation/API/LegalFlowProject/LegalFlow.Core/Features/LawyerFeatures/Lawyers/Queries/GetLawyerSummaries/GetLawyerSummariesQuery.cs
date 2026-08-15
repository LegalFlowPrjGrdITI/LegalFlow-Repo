using DocumentFormat.OpenXml.Wordprocessing;
using LegalFlow.Entities.Models;
using LegalFlow.Entities.Models.Users;
using System;
using System.Collections.Generic;
using System.Text;
namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerSummaries;





public class Filter
{

    public string? LawyerName { get; set; }=string.Empty;
    public string? OfficeName { get; set; } = string.Empty;
    public string? BarNumber { get; set; } = string.Empty;
    public bool? Availability { get; set; } = true;
    public decimal? MinRate { get; set; }
    public decimal? MaxRate { get; set; }
    public int? ExperienceYears { get; set; }
    public string? Bio { get; set; }
    public string? Qualifications { get; set; }

    // ===== Relationships =====

    // Lawyer M---M Specialization ("Has")
    //public ICollection<Specialization> Specializations { get; set; } = new List<Specialization>();
    public ICollection<Guid> Specializations { get; set; } = new List<Guid>();

    // Lawyer 1---M CaseAssignment ("Manage")
    //public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

    // Lawyer 1---M Review ("has")
    //public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public record GetLawyerSummariesQuery(Filter? Filter =null ,int PageNumber = 1, int PageSize = 10) : IRequest<Response<GetLawyerSummariesDto>>;

