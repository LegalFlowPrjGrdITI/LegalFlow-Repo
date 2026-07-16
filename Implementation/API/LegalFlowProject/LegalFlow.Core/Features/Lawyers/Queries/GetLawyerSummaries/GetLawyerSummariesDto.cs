using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.Lawyers.SharedDto;
using LegalFlow.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;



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

public record GetLawyerSummariesDto(int pageIndex, int PageSize,int totalPages,int totalCount, List<LawyerSummary> lawyers)
{
    public bool HasPreviousPage => pageIndex > 1;
    public bool HasNextPage => pageIndex < totalPages;
};





