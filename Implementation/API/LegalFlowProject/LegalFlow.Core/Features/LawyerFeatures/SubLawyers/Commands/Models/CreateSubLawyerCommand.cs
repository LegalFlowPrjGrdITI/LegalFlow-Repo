using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Models;

public class CreateSubLawyerCommand : IRequest<Response<SubLawyerResponse>>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? OfficeName { get; set; }
    public string? OfficePhone { get; set; }
    public string? OfficeAddress { get; set; }
    public string? Government { get; set; }
    public string? BarNumber { get; set; }
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }
    public bool Availability { get; set; } = true;
}
