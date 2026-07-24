using DocumentFormat.OpenXml.Features;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.Notifications.Queries.Models
{
    public class GetMyNotificationsQuery : IRequest<Response<List<NotificationResponse>>>
    {
    }

    public class NotificationResponse
    {
        public Guid Id { get; set; }
        public LegalFlow.Entities.Enums.EventType EventType { get; set; }
        public ReferenceType ReferenceType { get; set; }
        public Guid? ReferenceId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}