using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;

public class SubLawyerResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
    public string? OfficeName { get; set; }
    public string? OfficePhone { get; set; }
    public string? OfficeAddress { get; set; }
    public string? Government { get; set; }
    public string? BarNumber { get; set; }
    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }
    public UserStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? TemporaryPassword { get; set; }
}
