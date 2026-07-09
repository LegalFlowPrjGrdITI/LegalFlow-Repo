namespace LegalFlow.Entities.Models.Users;

public class Client : User
{
    public string NationalId { get; set; } = string.Empty;

    // ------------------------ Relationships 
    // Client 1---M CaseAssignment ("Has")
    //public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

    ////// Client 1---M Review ("Makes")
    //public ICollection<Review> Reviews { get; set; } = new List<Review>();

    ////// Client 1---M Consultation ("Makes")
    //public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    //// Client 1---M Conversation ("Makes")
    //public ICollection<Message> Messages { get; set; } = new List<Message>();
}
