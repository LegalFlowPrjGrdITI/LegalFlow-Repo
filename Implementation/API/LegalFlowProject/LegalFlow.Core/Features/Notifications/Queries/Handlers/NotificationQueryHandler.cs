
namespace LegalFlow.Core.Features.Notifications.Queries.Handlers
{
    public class NotificationQueryHandler : ResponseHandler, IRequestHandler<GetMyNotificationsQuery, Response<List<NotificationResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NotificationQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<List<NotificationResponse>>> Handle(GetMyNotificationsQuery request, CancellationToken cancellationToken)
        {
            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<List<NotificationResponse>>();

            var notifications = await _repositoryManager.NotificationRepository.GetTableNoTracking()
                .Where(n => n.RecipientId == userId.Value)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationResponse
                {
                    Id = n.Id,
                    EventType = n.EventType,
                    ReferenceType = n.ReferenceType,
                    ReferenceId = n.ReferenceId,
                    Title = n.Title,
                    Body = n.Body,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Success(notifications);
        }

        //private Guid? GetCurrentUserId()
        //{
        //    var idClaim = _httpContextAccessor.HttpContext?.User?.Claims
        //        .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        //    return Guid.TryParse(idClaim, out var id) ? id : null;
        //}
    }
}