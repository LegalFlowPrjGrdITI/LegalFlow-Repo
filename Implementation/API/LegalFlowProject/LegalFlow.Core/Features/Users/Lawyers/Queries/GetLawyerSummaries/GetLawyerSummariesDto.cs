using LegalFlow.Core.Features.Users.Lawyers.SharedDto;

namespace LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerSummaries;



public class LawyerSummary
{

    public string OfficeName { get; set; } = string.Empty;


    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }

    public ICollection<SpecializationDto> Specializations { get; set; } = new List<SpecializationDto>();//



}


//public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
//   public bool HasPreviousPage => PageIndex > 1;
//   public bool HasNextPage => PageIndex < TotalPages;

public record GetLawyerSummariesDto(int pageIndex, int PageSize, int totalPages, int totalCount, List<LawyerSummary> lawyers)
{
    public bool HasPreviousPage => pageIndex > 1;
    public bool HasNextPage => pageIndex < totalPages;
};





