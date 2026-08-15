namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerDetails;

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

    public ICollection<SpecializationDto> Specializations { get; set; } = new List<SpecializationDto>();//
}
