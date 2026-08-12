
using LegalFlow.Core.Features.Consultations.Queries.Models;


namespace LegalFlow.Core.Features.Consultations.Queries.Handlers;

public class GetMyConsultationsQueryHandler : ResponseHandler, IRequestHandler<GetMyConsultationsQuery, Response<List<ConsultationResponse>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetMyConsultationsQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<List<ConsultationResponse>>> Handle(GetMyConsultationsQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<List<ConsultationResponse>>();

        var role = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;

        var query = _repositoryManager.ConsultationRepository.GetTableNoTracking()
            .Include(c => c.Lawyer)
            .Include(c => c.Client)
            .AsQueryable();

        query = role == "Lawyer"
            ? query.Where(c => c.LawyerId == currentUserId)
            : query.Where(c => c.ClientId == currentUserId);

        var result = await query
            .Select(c => new ConsultationResponse
            {
                Id = c.Id,
                Type = c.Type,
                Status = c.Status,
                Price = c.Price,
                PreferredDate = c.PreferredDate,
                LawyerNotes = c.LawyerResponseNotes,
                Description = c.Description,
                LawyerId = c.LawyerId,
                OtherPartyName = role == "Lawyer" ? c.Client.Name : c.Lawyer.Name
            })
            .ToListAsync(cancellationToken);

        return Success(result);
    }
}