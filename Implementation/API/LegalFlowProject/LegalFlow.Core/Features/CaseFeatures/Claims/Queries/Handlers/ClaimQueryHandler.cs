using LegalFlow.Core.Features.CaseFeatures.Claims.Queries.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Queries.Handlers
{
    public class ClaimQueryHandler : ResponseHandler, IRequestHandler<GetClaimByCaseIdQuery, Response<ClaimResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public ClaimQueryHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<ClaimResponse>> Handle(GetClaimByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var claim = await _repositoryManager.ClaimRepository.GetTableNoTracking()
                .Where(c => c.CaseId == request.CaseId)
                .Select(c => new ClaimResponse
                {
                    Id = c.Id,
                    Subject = c.Subject,
                    Facts = c.Facts,
                    Requests = c.Requests,
                    Amount = c.Amount
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (claim == null) return NotFound<ClaimResponse>();
            return Success(claim);
        }
    }
}