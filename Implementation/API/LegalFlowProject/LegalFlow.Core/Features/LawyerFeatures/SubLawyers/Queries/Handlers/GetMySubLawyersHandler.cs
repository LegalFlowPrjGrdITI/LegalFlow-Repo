using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Models;
using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;
using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Specifications;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Handlers;

public class GetMySubLawyersHandler : ResponseHandler,
    IRequestHandler<GetMySubLawyersQuery, Response<PaginatedResult<SubLawyerResponse>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetMySubLawyersHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IMapper mapper,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _mapper = mapper;
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Response<PaginatedResult<SubLawyerResponse>>> Handle(GetMySubLawyersQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (currentUserId == null) return Unauthorized<PaginatedResult<SubLawyerResponse>>();

        var supervisor = await _repositoryManager.LawyerRepository.GetTableNoTracking()
            .FirstOrDefaultAsync(l => l.Id == currentUserId, cancellationToken);

        if (supervisor == null || supervisor.SupervisorLawyerId != null)
            return Unauthorized<PaginatedResult<SubLawyerResponse>>();

        var specification = new SubLawyerSearchSpecification(
            currentUserId.Value,
            request.Search,
            request.Status,
            request.Availability);

        var query = _repositoryManager.LawyerRepository.GetTableNoTracking(specification)
            .OrderByDescending(l => l.CreatedAt);

        var result = await _mapper.ProjectTo<SubLawyerResponse>(query)
            .ToPaginatedListAsync(request.PageNumber, request.PageSize);

        return Success(result);
    }
}
