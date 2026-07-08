using LegalFlow.Entities.Enums;


namespace LegalFlow.Entities.Models
{
    public class EventAttendance:BaseEntity
    {
         public AttendanceRole AttendanceRole { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Invited;
        public DateTime? JoinedAt { get; set; }

         public Guid EventId { get; set; }
        
        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
    }
}
