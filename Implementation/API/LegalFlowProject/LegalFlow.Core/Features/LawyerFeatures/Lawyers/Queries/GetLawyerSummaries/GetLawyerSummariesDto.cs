namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerSummaries;

public class LawyerSummary
{

    public string OfficeName { get; set; } = string.Empty;


    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }

    public ICollection<SpecializationDto> Specializations { get; set; } = new List<SpecializationDto>();//

}

public record GetLawyerSummariesDto(int pageIndex, int PageSize, int totalPages, int totalCount, List<LawyerSummary> lawyers)
{
    public bool HasPreviousPage => pageIndex > 1;
    public bool HasNextPage => pageIndex < totalPages;
};
