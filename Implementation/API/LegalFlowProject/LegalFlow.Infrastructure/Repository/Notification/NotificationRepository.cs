
namespace LegalFlow.Infrastructure.Repository.Notification
{
    public class NotificationRepository : GenericRepository<Entities.Models.Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
