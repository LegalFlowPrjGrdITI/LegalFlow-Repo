using LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Specifications;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Handlers
{
    public class CaseQueryHandler : ResponseHandler,
     IRequestHandler<GetCaseByIdQuery, Response<CaseResponse>>,
     IRequestHandler<GetCasePaginationQuery, PaginatedResult<CaseResponse>>,
     IRequestHandler<GetCaseDetailsQuery, Response<CaseDetailsResponse>>,
     IRequestHandler<GetMyCasesQuery, Response<PaginatedResult<CaseResponse>>>,
     IRequestHandler<GetLawyerCasesQuery, Response<PaginatedResult<CaseResponse>>>,
     IRequestHandler<GetLawyerClientCasesQuery, Response<List<LawyerClientCaseResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CaseQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor,
            IMediator mediator) : base(stringLocalizer)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
            _mediator = mediator;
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
                                      && ca.Status != Entities.Enums.AssignmentStatus.Unassigned
                                      && ca.UnassignedAt == null
                                      )
                            .Select(ca => ca.Client!.Name)
                            .FirstOrDefault()
                    });

            return await query.ToPaginatedListAsync(request.PageNumber, request.PageSize);
        }

        public async Task<Response<PaginatedResult<CaseResponse>>> Handle(GetMyCasesQuery request, CancellationToken cancellationToken)
        {
            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<PaginatedResult<CaseResponse>>();

            var query = _repositoryManager.CaseRepository.GetTableNoTracking()
                .Where(c => c.CaseAssignments.Any(ca => ca.ClientId == userId
                        && ca.RecipientType == Entities.Enums.RecipientType.Client
                        && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                        && ca.Status != Entities.Enums.AssignmentStatus.Unassigned
                        && ca.UnassignedAt == null
                        )
                       
                )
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
                    CreatedByUserName = c.CreatedByUser.Name,
                    CourtName = c.Court.Name,
                    NextSession = c.Sessions
                        .Where(s => s.StartAt >= DateTime.UtcNow)
                        .OrderBy(s => s.StartAt)
                        .Select(s => new SessionSummary
                        {
                            Id = s.Id,
                            Number = s.Number,
                            Date = s.Date,
                            StartAt = s.StartAt,
                            Notes = s.Notes
                        })
                        .FirstOrDefault(),
                    ClientName = c.CaseAssignments
                        .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Client
                                  && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                  && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                        .Select(ca => ca.Client!.Name)
                        .FirstOrDefault()
                });

            return Success(await query.ToPaginatedListAsync(request.PageNumber, request.PageSize));
        }
        public async Task<Response<PaginatedResult<CaseResponse>>> Handle(GetLawyerCasesQuery request, CancellationToken cancellationToken)
        {
            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<PaginatedResult<CaseResponse>>();

            var lawyer = await _repositoryManager.LawyerRepository
                .GetTableNoTracking()
                .FirstOrDefaultAsync(l => l.Id == userId, cancellationToken);

            var isSupervisor = lawyer == null || lawyer.SupervisorLawyerId == null;

            CaseStatusSearchSpecification filter = null;
            if (request.Filter != null)
            {
                filter = new CaseStatusSearchSpecification(request.Filter);
            }

            var query = _repositoryManager.CaseRepository.GetTableNoTracking(filter)
                .Where(c => isSupervisor
                    ? c.CreatedByUserId == userId
                      || c.CaseAssignments.Any(ca => ca.AssignedByUserId == userId)
                      || c.CaseAssignments.Any(ca => ca.LawyerId == userId)
                    : c.CaseAssignments.Any(ca => ca.LawyerId == userId && ca.Status != Entities.Enums.AssignmentStatus.Unassigned))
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
                    CourtName = c.Court.Name,
                    AssignedLawyerName = c.CaseAssignments
                        .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Lawyer
                                  && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                  && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                        .Select(ca => ca.Lawyer!.Name)
                        .FirstOrDefault(),
                    AssignedLawyerEmail = c.CaseAssignments
                        .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Lawyer
                                  && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                  && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                        .Select(ca => ca.Lawyer!.Email)
                        .FirstOrDefault(),
                    ClientName = c.CaseAssignments
                        .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Client
                                  && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                  && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                        .Select(ca => ca.Client!.Name)
                        .FirstOrDefault()
                });

            return Success(await query.ToPaginatedListAsync(request.PageNumber, request.PageSize));
        }
        public async Task<Response<CaseDetailsResponse>> Handle(GetCaseDetailsQuery request, CancellationToken cancellationToken)
        {
            var caseEntity = await _repositoryManager.CaseRepository
                .GetTableNoTracking()
                .Include(c => c.CaseParties)
                .Include(c => c.Claims)
                .Include(c => c.Sessions)
                .Include(c => c.Court)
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

                CourtName = caseEntity.Court.Name ?? "غير محددة",

                Parties = caseEntity.CaseParties.Select(p => new CasePartyResponse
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

        public async Task<Response<List<LawyerClientCaseResponse>>> Handle(GetLawyerClientCasesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = (await _mediator.Send(new GetUserIdQuery())).Data;
                if (userId == Guid.Empty) return Unauthorized<List<LawyerClientCaseResponse>>("هذا المستخدم غير موجود");

                var lawyer = await _repositoryManager.LawyerRepository
                    .GetTableNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == userId, cancellationToken);

                var isSupervisor = lawyer == null || lawyer.SupervisorLawyerId == null;

                var result = await _repositoryManager.CaseRepository.GetTableNoTracking()
                    .Where(c => isSupervisor
                        ? c.CreatedByUserId == userId
                          || c.CaseAssignments.Any(ca => ca.AssignedByUserId == userId)
                          || c.CaseAssignments.Any(ca => ca.LawyerId == userId)
                        : c.CaseAssignments.Any(ca => ca.LawyerId == userId && ca.Status != Entities.Enums.AssignmentStatus.Unassigned))
                    .Select(c => new LawyerClientCaseResponse
                    {
                        Id = c.Id,
                        Title = c.Title,
                        ClientName = c.CaseAssignments
                            .Where(ca => ca.RecipientType == Entities.Enums.RecipientType.Client
                                      && ca.Status != Entities.Enums.AssignmentStatus.Rejected
                                      && ca.Status != Entities.Enums.AssignmentStatus.Unassigned)
                            .Select(ca => ca.Client!.Name)
                            .FirstOrDefault()
                    }).ToListAsync();

                return Success(result, null, "تم ارجاع القضايا بنجاح");
            }
            catch (Exception)
            {
                return BadRequest<List<LawyerClientCaseResponse>>("حدث خطأ اثناء جلب البيانات");

                throw;
            }
        }
    }
}
