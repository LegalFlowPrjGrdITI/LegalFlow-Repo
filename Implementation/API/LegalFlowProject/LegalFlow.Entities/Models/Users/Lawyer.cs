namespace LegalFlow.Entities.Models.Users;

public class Lawyer : User
{
    public string OfficeName { get; set; } = string.Empty;

    // محامي في نقابة المحاميين؟
    public string BarNumber { get; set; } = string.Empty;
    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }
    public string? Qualifications { get; set; }

    // ===== Relationships =====
    public ICollection<SubLawyer> SubLawyers { get; set; } = new HashSet<SubLawyer>();
}
