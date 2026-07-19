
using LegalFlow.Core.Features.Lawyers.Specifications;

namespace LegalFlow.Core.Features.Cases.Queries.Handlers
{
    public class CaseQueryHandler : ResponseHandler,
     IRequestHandler<GetCaseByIdQuery, Response<CaseResponse>>,
     IRequestHandler<GetCasePaginationQuery, PaginatedResult<CaseResponse>>,
     IRequestHandler<GetCaseDetailsQuery, Response<CaseDetailsResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;

        public CaseQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<CaseResponse>> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
        {
            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .Include(c => c.CaseAssignments)
                    .ThenInclude(ca => ca.Client)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

                    if (caseEntity == null) return NotFound<CaseResponse>();

                    var result = _mapper.Map<CaseResponse>(caseEntity);
                    result.ClientName = caseEntity.CaseAssignments
                        .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Client
                                  && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                  && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                        .Select(ca => ca.Client!.Name)
                        .FirstOrDefault();

            return Success(result);
        }

        public async Task<PaginatedResult<CaseResponse>> Handle(GetCasePaginationQuery request, CancellationToken cancellationToken)
        {
            CaseStatusSearchSpecification filter = null;
            if (request.Filter != null)
            {
                filter = new CaseStatusSearchSpecification(request.Filter);
            }

            var status = _repositoryManager.CaseRepository
                                           .GetTableNoTracking()
                                           .GroupBy(c => c.Status)
                                            .Select(g => new
                                            {
                                                Status = g.Key,
                                                Count = g.Count()
                                            })
                                            .ToList();
            

            var query = _repositoryManager.CaseRepository.GetTableNoTracking(filter)
                    .Select(c => new CaseResponse
                    {
                        Id = c.Id,
                        Number = c.Number,
                        Title = c.Title,
                        Description = c.Description,
                        Type = c.Type,
                        RiskLevel = c.RiskLevel,
                        Status = c.Status,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        CreatedByUserId = c.CreatedByUserId,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        ClientName = c.CaseAssignments
                            .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Client
                                      && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                      && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                            .Select(ca => ca.Client!.Name)
                            .FirstOrDefault()
                    });

            return await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
        }
        public async Task<Response<CaseDetailsResponse>> Handle(GetCaseDetailsQuery request, CancellationToken cancellationToken)
        {
            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .Include(c => c.CaseParties)
                .Include(c => c.Claims)
                .Include(c => c.Sessions)
                .Include(c => c.Courts)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (caseEntity == null) return NotFound<CaseDetailsResponse>();

            var nextSession = caseEntity.Sessions
                .Where(s => s.StartAt >= DateTime.UtcNow)
                .OrderBy(s => s.StartAt)
                .FirstOrDefault();

            var claim = caseEntity.Claims.FirstOrDefault();

            var result = new CaseDetailsResponse
            {
                Id = caseEntity.Id,
                Number = caseEntity.Number,
                Title = caseEntity.Title,
                Description = caseEntity.Description,
                Type = caseEntity.Type,
                RiskLevel = caseEntity.RiskLevel,
                Status = caseEntity.Status,
                StartDate = caseEntity.StartDate,
                EndDate = caseEntity.EndDate,
                UpdatedAt = caseEntity.UpdatedAt,
                CourtName = caseEntity.Courts.FirstOrDefault()?.Name,
                Parties = caseEntity.CaseParties.Select(p => new Features.CaseParty.Queries.Models.CasePartyResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Role = p.Role
                }).ToList(),
                Claim = claim == null ? null : new ClaimSummary
                {
                    Subject = claim.Subject,
                    Facts = claim.Facts,
                    Requests = claim.Requests,
                    Amount = claim.Amount
                },
                NextSession = nextSession == null ? null : new SessionSummary
                {
                    Id = nextSession.Id,
                    Number = nextSession.Number,
                    Date = nextSession.Date,
                    StartAt = nextSession.StartAt,
                    Notes = nextSession.Notes
                }
            };

            return Success(result);
        }
    }
}
