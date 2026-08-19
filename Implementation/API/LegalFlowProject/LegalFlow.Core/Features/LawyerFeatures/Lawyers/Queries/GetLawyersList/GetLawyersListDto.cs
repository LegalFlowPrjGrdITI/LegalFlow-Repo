public class LawyersList
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    //public string OfficeName { get; set; } = string.Empty;


    public bool Availability { get; set; } = true;
    public decimal Rate { get; set; }
    public int ExperienceYears { get; set; }
    //public string? Bio { get; set; }

    public Guid? SupervisorLawyerId { get; set; }

    public bool IsSupervisor => SupervisorLawyerId == null;

    public ICollection<SpecializationDto> Specializations { get; set; } = new List<SpecializationDto>();//
}

public record GetLawyersListDto(Guid LawyerId, List<LawyersList> lawyers)
{
};