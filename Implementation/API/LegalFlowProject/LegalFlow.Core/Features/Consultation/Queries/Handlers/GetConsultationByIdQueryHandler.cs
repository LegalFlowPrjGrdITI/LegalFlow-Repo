
using LegalFlow.Core.Features.Consultations.Queries.Models;


namespace LegalFlow.Core.Features.Consultations.Queries.Handlers;

public class GetConsultationByIdQueryHandler : ResponseHandler,
    IRequestHandler<GetConsultationByIdQuery, Response<ConsultationDetailsResponse>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetConsultationByIdQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<Response<ConsultationDetailsResponse>> Handle(GetConsultationByIdQuery request, CancellationToken cancellationToken)
    {
        var consultation = await _repositoryManager.ConsultationRepository
            .GetTableNoTracking()
            .Include(c => c.Lawyer)
            .Include(c => c.Client)
            .Include(c => c.ContactInfo)
            .Include(c => c.Documents)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (consultation == null)
            return NotFound<ConsultationDetailsResponse>("الاستشارة غير موجودة");

        var response = new ConsultationDetailsResponse
        {
            Id = consultation.Id,
            LawyerId = consultation.LawyerId,
            LawyerName = consultation.Lawyer != null ? consultation.Lawyer.Name : string.Empty,
            ClientName = consultation.Client != null ? consultation.Client.Name : string.Empty,
            ClientId = consultation.ClientId,
            Type = consultation.Type,
            Status = consultation.Status,
            Description = consultation.Description ?? string.Empty,
            PreferredDate = consultation.PreferredDate,
            PreferredTime = consultation.PreferredTime,
            DurationMinutes = consultation.DurationMinutes,
            Price = consultation.Price,
            ResponseNotes = consultation.LawyerResponseNotes,
            FullName = consultation.ContactInfo?.FullName ?? string.Empty,
            Phone = consultation.ContactInfo?.Phone ?? string.Empty,
            Email = consultation.ContactInfo?.Email ?? string.Empty,
            Address = consultation.ContactInfo?.Address ?? string.Empty,
            CreatedAt = consultation.CreatedAt,
            Attachments = consultation.Documents.Select(d => new ConsultationAttachmentDto
            {
                Id = d.Id,
                FileName = d.FileName,
                FilePath = d.FilePath
            }).ToList()

        };

        return Success(response);
    }
}