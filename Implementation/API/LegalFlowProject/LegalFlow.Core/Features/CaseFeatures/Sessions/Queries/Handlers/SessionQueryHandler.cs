using LegalFlow.Core.Features.CaseFeatures.Sessions.Queries.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Queries.Handlers
{
    public class SessionQueryHandler
        : ResponseHandler,
          IRequestHandler<GetSessionsByCaseIdQuery, Response<List<SessionResponse>>>,
          IRequestHandler<GetCalendarSessionsQuery, Response<List<SessionCalendarResponse>>>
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
                    Notes = s.Notes,
                    Title=s.Title,
                    Location=s.Location,
                    Status = s.Status,
                    Type= s.Type
                })
                .ToListAsync(cancellationToken);

            return Success(sessions);
        }

        public async Task<Response<List<SessionCalendarResponse>>> Handle(GetCalendarSessionsQuery request,CancellationToken cancellationToken)
        {
            var sessions = await _repositoryManager.SessionRepository
                .GetTableNoTracking()
                .OrderBy(s => s.StartAt)
                .Select(s => new SessionCalendarResponse
                {
                    Id = s.Id,
                    Title = s.Title,
                    Date = s.Date,
                    StartAt = s.StartAt,
                    EndAt = s.EndAt,
                    Type = s.Type,
                    Status = s.Status,
                    CaseId = s.CaseId,
                    CaseNumber = s.Case.Number
                })
                .ToListAsync(cancellationToken);


            return Success(sessions);
        }
    }
}