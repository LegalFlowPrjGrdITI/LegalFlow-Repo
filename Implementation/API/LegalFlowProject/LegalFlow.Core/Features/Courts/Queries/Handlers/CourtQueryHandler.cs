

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
            var court = await _repositoryManager.CourtRepository.GetTableNoTracking()
                .Where(c => c.CaseId == request.CaseId)
                .Select(c => new CourtResponse { Id = c.Id, Name = c.Name, Location = c.Location })
                .FirstOrDefaultAsync(cancellationToken);

            if (court == null) return NotFound<CourtResponse>();
            return Success(court);
        }
    }
}