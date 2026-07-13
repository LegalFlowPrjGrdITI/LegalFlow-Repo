using LegalFlow.Entities.Enums;
namespace LegalFlow.Core.Features.CaseAssignments.Commands.Handlers
{
    public class CaseAssignmentCommandHandler : ResponseHandler,
        IRequestHandler<AssignClientCommand, Response<string>>,
        IRequestHandler<RespondToAssignmentCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CaseAssignmentCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<string>> Handle(AssignClientCommand request, CancellationToken cancellationToken)
        {

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null) return Unauthorized<string>();

            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CaseId, cancellationToken);

            if (caseEntity == null) return NotFound<string>();

            var assignment = new CaseAssignment
            {
                CaseId = request.CaseId,
                RecipientType = RecipientType.Client,
                ClientId = request.ClientId,
                LawyerId = null,
                AssignedByUserId = currentUserId.Value,
                Status = AssignmentStatus.Pending,   // دايمًا Pending، مفيش استثناء
                Approved = false,
                AssignedAt = DateTime.UtcNow
            };

            await _repositoryManager.CaseAssignmentRepository.AddAsync(assignment);
            await _repositoryManager.CaseAssignmentRepository.SaveChangesAsync();

            // الجزء الناقص: بعت الإشعار فعليًا للعميل
            var notification = new Notification
            {
                EventType = EventType.CaseAssignmentRequest,
                RecipientType = RecipientType.Client,
                ReferenceType = ReferenceType.CaseAssignment,
                ReferenceId = assignment.Id,
                Title = "طلب انضمام لقضية",
                Body = $"محامي عايز يضمك كعميل في قضية رقم {caseEntity.Number}. برجاء المراجعة والموافقة أو الرفض.",
                TriggeredByUserId = currentUserId.Value,
                RecipientId = request.ClientId
            };

            await _repositoryManager.NotificationRepository.AddAsync(notification);
            await _repositoryManager.NotificationRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }
        public async Task<Response<string>> Handle(RespondToAssignmentCommand request, CancellationToken cancellationToken)
        {
            var assignment = await _repositoryManager.CaseAssignmentRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(a => a.Id == request.AssignmentId, cancellationToken);

            if (assignment == null) return NotFound<string>();

            if (assignment.Status != AssignmentStatus.Pending)
                return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.AlreadyExists]);
           
            assignment.Status = request.Approve ? AssignmentStatus.Approved : AssignmentStatus.Rejected;
            assignment.Approved = request.Approve;

            if (!request.Approve)
                assignment.UnassignedAt = DateTime.UtcNow;

            await _repositoryManager.CaseAssignmentRepository.UpdateAsync(assignment);
            await _repositoryManager.CaseAssignmentRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }

        private Guid? GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == nameof(UserClaimModel.Id))?.Value;

            return Guid.TryParse(idClaim, out var id) ? id : null;
        }
    }
}
