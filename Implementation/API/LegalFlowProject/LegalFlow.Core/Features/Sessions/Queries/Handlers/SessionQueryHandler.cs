
namespace LegalFlow.Core.Features.Sessions.Queries.Handlers
{
    public class SessionQueryHandler : ResponseHandler, IRequestHandler<GetSessionsByCaseIdQuery, Response<List<SessionResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public SessionQueryHandler(IStringLocalizer<SharedResources> stringLocalizer, IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<SessionResponse>>> Handle(GetSessionsByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var sessions = await _repositoryManager.SessionRepository.GetTableNoTracking()
                .Where(s => s.CaseId == request.CaseId)
                .OrderBy(s => s.StartAt)
                .Select(s => new SessionResponse
                {
                    Id = s.Id,
                    Number = s.Number,
                    Date = s.Date,
                    StartAt = s.StartAt,
                    EndAt = s.EndAt,
                    Notes = s.Notes
                })
                .ToListAsync(cancellationToken);

            return Success(sessions);
        }
    }
}