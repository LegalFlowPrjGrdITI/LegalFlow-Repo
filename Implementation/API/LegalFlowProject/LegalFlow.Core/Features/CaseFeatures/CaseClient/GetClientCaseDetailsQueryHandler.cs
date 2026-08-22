using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.ClientCaseDetails.Queries.Results;
using LegalFlow.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace LegalFlow.Core.Features.ClientCaseDetails.Queries;

public sealed class GetClientCaseDetailsQueryHandler
    : ResponseHandler,
      IRequestHandler<GetClientCaseDetailsQuery, Response<ClientCaseDetailsResponse>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public GetClientCaseDetailsQueryHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<ClientCaseDetailsResponse>> Handle(
        GetClientCaseDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId;

        // ==========================================
        // Get Case + Verify Current Client Ownership
        // ==========================================

        var caseEntity = await _repositoryManager.CaseRepository
    .GetTableNoTracking()
    .Include(c => c.CaseAssignments)
        .ThenInclude(ca => ca.Lawyer)
    .Include(c => c.Court)
    .Include(c => c.Sessions)
    .Include(c => c.Claims)
    .Include(c => c.Documents)
    .FirstOrDefaultAsync(
        c => c.Id == request.CaseId,
        cancellationToken);

        if (caseEntity is null)
            return NotFound<ClientCaseDetailsResponse>();

        // العميل لازم يكون متعيّن فعلاً على القضية دي عشان يشوف تفاصيلها
        var isAssignedToCase = caseEntity.CaseAssignments
            .Any(ca =>
                ca.RecipientType == RecipientType.Client &&
                ca.ClientId == currentUserId &&
                ca.Status != AssignmentStatus.Rejected &&
                ca.Status != AssignmentStatus.Unassigned &&
                ca.UnassignedAt == null);

        if (!isAssignedToCase)
            return NotFound<ClientCaseDetailsResponse>();


        // ==========================================
        // Current Lawyer
        // ==========================================

        var lawyer = caseEntity.CaseAssignments
    .Where(ca =>
        ca.LawyerId != null &&
        ca.Lawyer != null &&
        ca.UnassignedAt == null &&
        ca.Status != AssignmentStatus.Rejected &&
        ca.Status != AssignmentStatus.Unassigned)
    .OrderByDescending(ca => ca.AssignedAt)
    .Select(ca => ca.Lawyer)
    .FirstOrDefault();

        // ==========================================
        // Claim
        // ==========================================

        var claim = caseEntity.Claims
            .FirstOrDefault();


        // ==========================================
        // Documents
        // Latest 3
        // ==========================================

        var totalDocuments = caseEntity.Documents.Count;

        var documents = caseEntity.Documents
            .OrderByDescending(d => d.CreatedAt)
            .Take(3)
            .Select(d => new ClientCaseDocumentResponse
            {
                Id = d.Id,
                FileName = d.FileName,
                ContentType = d.ContentType,
                FileSize = d.FileSize,
                IsConfidential = d.IsConfidential,
                CreatedAt = d.CreatedAt
            })
            .ToList();


        // ==========================================
        // Sessions
        // ==========================================

        var sessions = caseEntity.Sessions
            .OrderByDescending(s => s.Date)
            .Select(s => new ClientCaseSessionResponse
            {
                Id = s.Id,
                Number = s.Number,
                Date = s.Date,
                StartAt = s.StartAt,
                EndAt = s.EndAt,
                Notes = s.Notes,
                Title = s.Title,
                Type = (int)s.Type,
                Location = s.Location,
                Status = (int)s.Status
            })
            .ToList();


        // ==========================================
        // Result
        // ==========================================

        var result = new ClientCaseDetailsResponse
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
            Notes = caseEntity.Notes,

            Lawyer = lawyer is null
                ? null
                : new ClientCaseLawyerResponse
                {
                    Id = lawyer.Id,
                    Name = lawyer.Name,
                    ImageUrl = lawyer.ImageUrl
                },

            Court = caseEntity.Court is null
                ? null
                : new ClientCaseCourtResponse
                {
                    Id = caseEntity.Court.Id,
                    Name = caseEntity.Court.Name,
                    Location = caseEntity.Court.Location
                },

            Sessions = sessions,

            Claim = claim is null
                ? null
                : new ClientCaseClaimResponse
                {
                    Id = claim.Id,
                    Subject = claim.Subject,
                    Facts = claim.Facts,
                    Requests = claim.Requests,
                    Amount = claim.Amount
                },

            Documents = new ClientCaseDocumentsResponse
            {
                TotalCount = totalDocuments,
                Items = documents
            }
        };

        return Success(result);
    }
}