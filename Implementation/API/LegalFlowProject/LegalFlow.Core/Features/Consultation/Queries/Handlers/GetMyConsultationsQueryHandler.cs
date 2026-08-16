using LegalFlow.Core.Features.Consultations.Queries.Models;

namespace LegalFlow.Core.Features.Consultations.Queries.Handlers;

public class GetMyConsultationsQueryHandler : ResponseHandler, IRequestHandler<GetMyConsultationsQuery, Response<PagedResult<ConsultationResponse>>>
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

    public async Task<Response<PagedResult<ConsultationResponse>>> Handle(GetMyConsultationsQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<PagedResult<ConsultationResponse>>();

        var role = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;

        var query = _repositoryManager.ConsultationRepository.GetTableNoTracking()
            .Include(c => c.Lawyer)
            .Include(c => c.Client)
            .AsQueryable();

        query = role == "Lawyer"
            ? query.Where(c => c.LawyerId == currentUserId)
            : query.Where(c => c.ClientId == currentUserId);

        // 1. Get the total count before applying pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // 2. Apply Skip & Take for pagination
        var items = await query
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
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

        // 3. Wrap items in PagedResult
        var pagedResult = new PagedResult<ConsultationResponse>(
            items,
            totalCount,
            request.PageIndex,
            request.PageSize
        );

        return Success(pagedResult);
    }
}