using LegalFlow.Core.Bases;
using LegalFlow.Core.Features.Consultations.Commands.Models;
using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.Consultations.Commands.Handlers;

public class AddConsultationCommandHandler : ResponseHandler, IRequestHandler<AddConsultationCommand, Response<Guid>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AddConsultationCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<Guid>> Handle(AddConsultationCommand request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<Guid>();

        var client = await _repositoryManager.ClientRepository
            .GetTableNoTracking()
            .FirstOrDefaultAsync(c => c.Id == currentUserId, cancellationToken);

        if (client == null) return NotFound<Guid>("بيانات العميل غير موجودة");

        var fee = await _repositoryManager.ConsultationFeeRepository
            .GetTableNoTracking()
            .FirstOrDefaultAsync(f => f.LawyerId == request.LawyerId && f.Type == request.Type, cancellationToken);

        var consultation = new Consultation
        {
            LawyerId = request.LawyerId,
            ClientId = client.Id,
            CreatedByUserId = currentUserId.Value,
            Type = request.Type,
            Description = request.Description,
            PreferredDate = request.PreferredDate,
            CaseId = request.CaseId,
            Price = fee?.Price ?? 0,
            DurationMinutes = fee?.DurationMinutes ?? 0,
            Status = ConsultationStatus.Pending,
            ContactInfo = new ContactInfo
            {
                FullName = request.FullName,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address
            }
        };

        await _repositoryManager.ConsultationRepository.AddAsync(consultation);
        await _repositoryManager.SaveChangesAsync();

        await _repositoryManager.NotificationRepository.AddAsync(new Notification
        {
            EventType = EventType.CaseAssignmentRequest,
            RecipientType = RecipientType.Lawyer,
            ReferenceType = ReferenceType.CaseAssignment,
            ReferenceId = consultation.Id,
            Title = "طلب استشارة جديد",
            Body = $"وصلك طلب استشارة جديد ({request.Type})",
            TriggeredByUserId = currentUserId.Value,
            RecipientId = request.LawyerId,
        });

        await _repositoryManager.SaveChangesAsync();

        return Success(consultation.Id);
    }
}