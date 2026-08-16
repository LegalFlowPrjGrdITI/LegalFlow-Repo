using LegalFlow.Entities.Enums.Users;

public sealed record LawyerSearchDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? ImageUrl { get; init; }

    public string Government { get; init; } = string.Empty;

    public int ExperienceYears { get; init; }

    public decimal Rate { get; init; }

    public int ReviewsCount { get; init; }

    public UserStatus Status { get; set; }
    public bool Availability { get; init; }

    public string? Bio { get; init; }

    public List<string> Specializations { get; init; } = [];
}