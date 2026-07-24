namespace LegalFlow.Core.Features.Notifications.Commands.Models
{
    public class MarkNotificationAsReadCommand : IRequest<Response<string>>
    {
        public Guid Id { get; set; }
        public MarkNotificationAsReadCommand(Guid id) => Id = id;
    }
}