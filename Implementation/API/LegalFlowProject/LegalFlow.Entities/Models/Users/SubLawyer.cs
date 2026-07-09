namespace LegalFlow.Entities.Models.Users;

public class SubLawyer : User
{
    public Guid LawyerId { get; set; }
    public Lawyer Lawyer { get; set; } = null!;

    public string BarNumber { get; set; } = string.Empty;

    //Junior Lawyer,Senior Lawyer,Legal Consultant,Associate,Partner
    public LawyerPosition Position { get; set; }

    public int ExperienceYears { get; set; }

    public bool IsActive { get; set; } = true;
}