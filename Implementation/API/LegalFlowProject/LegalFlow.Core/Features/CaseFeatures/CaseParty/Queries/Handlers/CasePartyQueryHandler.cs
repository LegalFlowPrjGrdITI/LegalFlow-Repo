using LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Handlers
{
    public class CasePartyQueryHandler : ResponseHandler,
        IRequestHandler<GetCasePartiesQuery, Response<List<CasePartyResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public CasePartyQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<CasePartyResponse>>> Handle(GetCasePartiesQuery request, CancellationToken cancellationToken)
        {
            var parties = await _repositoryManager.CasePartyRepository
                .GetTableNoTracking()
                .Where(p => p.CaseId == request.CaseId)
                .Select(p => new CasePartyResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Role = p.Role
                })
                .ToListAsync(cancellationToken);

            return Success(parties);
        }
    }
}