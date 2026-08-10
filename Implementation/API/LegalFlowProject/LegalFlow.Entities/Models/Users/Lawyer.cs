using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Entities.Models.Users;

public class Lawyer : User
{
    public string OfficeName { get; set; } = string.Empty;
    public string OfficePhone { get; set; } = string.Empty;
    public string OfficeAddress { get; set; } = string.Empty;
    public string Government { get; set; } = string.Empty;
    public string BarNumber { get; set; } = string.Empty;
    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    public string? Bio { get; set; }
    public string? Qualifications { get; set; }
    public Guid? SupervisorLawyerId { get; set; }
    public Lawyer? SupervisorLawyer { get; set; }
    public ICollection<Lawyer> JuniorLawyers { get; set; } = new List<Lawyer>();
    public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<ConversationLawyerAI> ConversationLawyerAIs { get; set; } = new List<ConversationLawyerAI>();

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<ConsultationFee> ConsultationFees { get; set; } = new List<ConsultationFee>();


    public ICollection<Qualification> Qualification { get; set; } = [];
    public ICollection<LawyerSpecialization> lawyerSpecializations { get; set; }= new List<LawyerSpecialization>();

    public ICollection<LawyerWorkingHours> LawyerWorkingHours { get; set; } = [];


    
}


public class Qualification:BaseEntity
{

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; }

    public Lawyer Lawyer { get; set; }
    public Guid LawyerId { get; set; }

}


public class qualificationResponse
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}