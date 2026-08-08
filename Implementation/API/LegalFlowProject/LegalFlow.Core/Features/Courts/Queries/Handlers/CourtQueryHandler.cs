

namespace LegalFlow.Core.Features.Courts.Queries.Handlers
{
    public class CourtQueryHandler : ResponseHandler, IRequestHandler<GetCourtByCaseIdQuery, Response<CourtResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public CourtQueryHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<CourtResponse>> Handle(GetCourtByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var court = await _repositoryManager.CaseRepository.GetTableNoTracking()
                .Where(c => c.Id == request.CaseId && c.Court != null )
                .Select(c => new CourtResponse { Id = c.Court.Id, Name = c.Court.Name, Location = c.Court.Location })
                .FirstOrDefaultAsync(cancellationToken);
            

            

            if (court == null) return NotFound<CourtResponse>();
            return Success<CourtResponse>(court);
        }
    }
}