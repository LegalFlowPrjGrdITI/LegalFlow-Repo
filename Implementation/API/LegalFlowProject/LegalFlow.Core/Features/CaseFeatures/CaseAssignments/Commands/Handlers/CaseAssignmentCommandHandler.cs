using LegalFlow.API.Hubs;
using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models;
using LegalFlow.Entities.Enums;
using Microsoft.AspNetCore.SignalR;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Handlers
{
    public class CaseAssignmentCommandHandler : ResponseHandler,
        IRequestHandler<AssignLawyerCommand, Response<string>>,
        IRequestHandler<AssignClientCommand, Response<string>>,
        IRequestHandler<RespondToAssignmentCommand, Response<string>>,
        IRequestHandler<UnassignAssignmentCommand, Response<string>>
    {
        #region Fields
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHubContext<NotificationHub> _hubContext;

        #endregion

        #region Constructors
        public CaseAssignmentCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor,
            IHubContext<NotificationHub> hubContext
            ) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
            _hubContext = hubContext;
        }
        #endregion

        #region Handle Functions

        public async Task<Response<string>> Handle(AssignLawyerCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (currentUserId == null) return Unauthorized<string>();

            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CaseId, cancellationToken);

            if (caseEntity == null) return NotFound<string>();

            var lawyerExists = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .AnyAsync(l => l.Id == request.LawyerId, cancellationToken);

            if (!lawyerExists)
                return NotFound<string>("المحامي المحدد غير موجود في النظام.");

            var alreadyAssigned = await _repositoryManager.CaseAssignmentRepository
                .GetTableNoTracking()
                .AnyAsync(a => a.CaseId == request.CaseId
                            && a.RecipientType == RecipientType.Lawyer
                            && a.LawyerId == request.LawyerId
                            && a.Status != AssignmentStatus.Rejected
                            && a.Status != AssignmentStatus.Unassigned, cancellationToken);

            if (alreadyAssigned) return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.AlreadyExists]);

            var assignment = new Entities.Models.CaseAssignment
            {
                CaseId = request.CaseId,
                RecipientType = RecipientType.Lawyer, 
                LawyerId = request.LawyerId,         
                ClientId = null,                     
                AssignedByUserId = currentUserId.Value,
                Status = AssignmentStatus.Pending,
                Approved = false,
                AssignedAt = DateTime.UtcNow
            };

            await _repositoryManager.CaseAssignmentRepository.AddAsync(assignment);
            await _repositoryManager.CaseAssignmentRepository.SaveChangesAsync();

            var notification = new Entities.Models.Notification
            {
                EventType = EventType.CaseAssignmentRequest,
                RecipientType = RecipientType.Lawyer,
                ReferenceType = ReferenceType.CaseAssignment,
                ReferenceId = assignment.Id,
                Title = "طلب تعيين في قضية",
                Body = $"تم طلب تعيينك كمحامي في قضية رقم {caseEntity.Number}. برجاء المراجعة والموافقة أو الرفض.",
                TriggeredByUserId = currentUserId.Value,
                RecipientId = request.LawyerId
            };

            await _repositoryManager.NotificationRepository.AddAsync(notification);
            await _repositoryManager.NotificationRepository.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                title = notification.Title,
                body = notification.Body,
                createdAt = DateTime.UtcNow
            }, cancellationToken);
            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }

        public async Task<Response<string>> Handle(AssignClientCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (currentUserId == null) return Unauthorized<string>();

            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CaseId, cancellationToken);

            if (caseEntity == null) return NotFound<string>();

            var alreadyAssigned = await _repositoryManager.CaseAssignmentRepository
                .GetTableNoTracking()
                .AnyAsync(a => a.CaseId == request.CaseId
                            && a.RecipientType == RecipientType.Client
                            && a.ClientId == request.ClientId
                            && a.Status != AssignmentStatus.Rejected
                            && a.Status != AssignmentStatus.Unassigned, cancellationToken);

            if (alreadyAssigned) return BadRequest<string>((string)_sharedResources[SharedResourcesKeys.AlreadyExists]);

            var assignment = new Entities.Models.CaseAssignment
            {
                CaseId = request.CaseId,
                RecipientType = RecipientType.Client, 
                ClientId = request.ClientId,         
                LawyerId = null,                      
                AssignedByUserId = currentUserId.Value,
                Status = AssignmentStatus.Pending,
                Approved = false,
                AssignedAt = DateTime.UtcNow
            };

            await _repositoryManager.CaseAssignmentRepository.AddAsync(assignment);
            await _repositoryManager.CaseAssignmentRepository.SaveChangesAsync();

            var notification = new Entities.Models.Notification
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

            await _hubContext.Clients.User(request.ClientId.ToString()).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                title = notification.Title,
                body = notification.Body,
                createdAt = DateTime.UtcNow
            }, cancellationToken);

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

        public async Task<Response<string>> Handle(UnassignAssignmentCommand request, CancellationToken cancellationToken)
        {
            var assignment = await _repositoryManager.CaseAssignmentRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (assignment == null) return NotFound<string>();

            assignment.Status = AssignmentStatus.Unassigned;
            assignment.Approved = false;
            assignment.UnassignedAt = DateTime.UtcNow;

            await _repositoryManager.CaseAssignmentRepository.UpdateAsync(assignment);
            await _repositoryManager.CaseAssignmentRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
        #endregion
    }
}