

namespace LegalFlow.Entities.Models;

public class Specialization : BaseEntity
{
    public string Name { get; set; }

    public ICollection<LawyerSpecialization> lawyerSpecializations { get; set; } = new List<LawyerSpecialization>();

}
