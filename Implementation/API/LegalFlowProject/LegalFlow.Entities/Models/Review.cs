using LegalFlow.Entities.Models.Users;

namespace LegalFlow.Entities.Models
{
    public class Review:BaseEntity
    {
        
        public string Body { get; set; } = string.Empty;
        public int Rate { get; set; }

        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid LawyerId { get; set; }
        public Lawyer Lawyer { get; set; } = null!;
    }
}
