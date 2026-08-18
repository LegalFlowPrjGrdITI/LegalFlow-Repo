using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Handlers
{
    public class GetLawyerCaseStatisticsQueryHandler : ResponseHandler,
        IRequestHandler<GetLawyerCaseStatisticsQuery, Response<List<GetStatisticByCaseOrAllResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public GetLawyerCaseStatisticsQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<List<GetStatisticByCaseOrAllResponse>>> Handle(GetLawyerCaseStatisticsQuery request, CancellationToken cancellationToken)
        {
            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<List<GetStatisticByCaseOrAllResponse>>();

            var lawyer = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(l => l.Id == userId, cancellationToken);

            var isSupervisor = lawyer == null || lawyer.SupervisorLawyerId == null;

            var caseStatistic = _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .Where(c => isSupervisor
                    ? c.CreatedByUserId == userId
                      || c.CaseAssignments.Any(ca => ca.AssignedByUserId == userId && ca.UnassignedAt==null)
                      || c.CaseAssignments.Any(ca => ca.LawyerId == userId && ca.UnassignedAt==null)
                    : c.CaseAssignments.Any(ca => ca.LawyerId == userId && ca.UnassignedAt == null)
                    )
                .GroupBy(c => c.Status)
                .Select(g => new GetStatisticByCaseOrAllResponse
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToList();

            return Success(caseStatistic);
        }
    }
}
