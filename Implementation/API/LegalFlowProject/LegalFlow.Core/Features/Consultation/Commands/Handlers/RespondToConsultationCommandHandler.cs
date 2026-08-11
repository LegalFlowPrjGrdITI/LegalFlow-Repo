using LegalFlow.Core.Bases;
using LegalFlow.Core.Features.Consultations.Commands.Models;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.Consultations.Commands.Handlers;

public class RespondToConsultationCommandHandler : ResponseHandler, IRequestHandler<RespondToConsultationCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public RespondToConsultationCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<string>> Handle(RespondToConsultationCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<string>();

        var consultation = await _repositoryManager.ConsultationRepository
            .GetTableAsTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ConsultationId, cancellationToken);

        if (consultation == null) return NotFound<string>("الاستشارة غير موجودة");
        if (consultation.LawyerId != currentUserId) return Unauthorized<string>();
        if (consultation.Status != ConsultationStatus.Pending) return BadRequest<string>("تم الرد على هذا الطلب مسبقاً");

        consultation.Status = request.Approve ? ConsultationStatus.Approved : ConsultationStatus.Rejected;
        consultation.LawyerResponseNotes = request.ResponseNotes;
        consultation.UpdatedByUserId = currentUserId;

        await _repositoryManager.ConsultationRepository.UpdateAsync(consultation);

        var notificationMessage = request.Approve
            ? $"تم قبول طلب الاستشارة. {(!string.IsNullOrEmpty(request.ResponseNotes) ? "ملاحظات المحامي: " + request.ResponseNotes : "يمكنك الآن بدء التواصل.")}"
            : "اعتذر المحامي عن قبول طلب الاستشارة.";

        await _repositoryManager.NotificationRepository.AddAsync(new Notification
        {
            EventType = EventType.CaseAssignmentRequest,
            RecipientType = RecipientType.Client,
            ReferenceType = ReferenceType.CaseAssignment,
            ReferenceId = consultation.Id,
            Title = request.Approve ? "تم قبول طلب الاستشارة" : "تم رفض طلب الاستشارة",
            Body = notificationMessage,
            TriggeredByUserId = currentUserId.Value,
            RecipientId = consultation.ClientId,
        });

        await _repositoryManager.SaveChangesAsync();

        return Success("تم الرد على الطلب بنجاح");
    }
}