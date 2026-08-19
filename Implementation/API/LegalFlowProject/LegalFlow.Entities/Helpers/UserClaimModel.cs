namespace LegalFlow.Entities.Helpers;

public class UserClaimModel
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Role { get; set; }
    public bool IsSupervisor { get; set; }
    public string SupervisorLawyerId { get; set; }
    public string SupervisorName { get; set; }
}