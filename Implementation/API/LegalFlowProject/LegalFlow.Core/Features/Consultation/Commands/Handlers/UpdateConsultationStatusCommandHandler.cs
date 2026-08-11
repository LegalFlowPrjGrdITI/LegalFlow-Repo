
using LegalFlow.Core.Features.Consultations.Commands.Models;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.Consultations.Commands.Handlers;

public class UpdateConsultationStatusCommandHandler : ResponseHandler,
    IRequestHandler<UpdateConsultationStatusCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateConsultationStatusCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    private static readonly Dictionary<ConsultationStatus, ConsultationStatus[]> AllowedTransitions = new()
    {
        [ConsultationStatus.Approved] = new[]
        {
            ConsultationStatus.Completed,
            ConsultationStatus.Cancelled,
            ConsultationStatus.NoShow
        }
    };

    public async Task<Response<string>> Handle(UpdateConsultationStatusCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var consultation = await _repositoryManager.ConsultationRepository
            .GetTableAsTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ConsultationId, cancellationToken);

        if (consultation == null) return NotFound<string>("الاستشارة غير موجودة");
        if (consultation.LawyerId != currentUserId) return Unauthorized<string>();

        if (!AllowedTransitions.TryGetValue(consultation.Status, out var allowedNextStatuses)
            || !allowedNextStatuses.Contains(request.Status))
        {
            return BadRequest<string>("لا يمكن تحويل الاستشارة لهذه الحالة من حالتها الحالية");
        }

        consultation.Status = request.Status;
        consultation.UpdatedByUserId = currentUserId;

        await _repositoryManager.ConsultationRepository.UpdateAsync(consultation);

        var statusMessages = new Dictionary<ConsultationStatus, (string Title, string Body)>
        {
            [ConsultationStatus.Completed] = ("تم إنهاء الاستشارة", "تم إنهاء الاستشارة بنجاح."),
            [ConsultationStatus.Cancelled] = ("تم إلغاء الاستشارة", "تم إلغاء الاستشارة من قبل المحامي."),
            [ConsultationStatus.NoShow] = ("لم يتم الحضور", "تم تسجيل عدم حضورك للاستشارة."),
        };

        if (statusMessages.TryGetValue(request.Status, out var msg))
        {
            await _repositoryManager.NotificationRepository.AddAsync(new Notification
            {
                EventType = EventType.CaseAssignmentRequest,
                RecipientType = RecipientType.Client,
                ReferenceType = ReferenceType.CaseAssignment,
                ReferenceId = consultation.Id,
                Title = msg.Title,
                Body = msg.Body,
                TriggeredByUserId = currentUserId.Value,
                RecipientId = consultation.ClientId,
            });
        }

        await _repositoryManager.SaveChangesAsync();

        return Success("تم تحديث حالة الاستشارة بنجاح");
    }
}