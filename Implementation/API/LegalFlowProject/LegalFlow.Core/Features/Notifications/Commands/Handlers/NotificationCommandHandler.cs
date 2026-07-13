

namespace LegalFlow.Core.Features.Notifications.Commands.Handlers
{
    public class NotificationCommandHandler : ResponseHandler, IRequestHandler<MarkNotificationAsReadCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public NotificationCommandHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
        {
            var notification = await _repositoryManager.NotificationRepository.GetTableAsTracking()
                .FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

            if (notification == null) return NotFound<string>();

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _repositoryManager.NotificationRepository.UpdateAsync(notification);
            await _repositoryManager.NotificationRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}