using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Models;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Handlers
{
    public class GetAssignedLawyersByCaseIdQueryHandler : ResponseHandler,
        IRequestHandler<GetAssignedLawyersByCaseIdQuery, Response<List<AssignedLawyerResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetAssignedLawyersByCaseIdQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<AssignedLawyerResponse>>> Handle(GetAssignedLawyersByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var assignments = await _repositoryManager.CaseAssignmentRepository
                .GetTableNoTracking()
                .Where(ca => ca.CaseId == request.CaseId
                          && ca.RecipientType == RecipientType.Lawyer
                          && ca.Status != AssignmentStatus.Rejected
                          && ca.Status != AssignmentStatus.Unassigned
                          && ca.Approved)
                .Select(ca => new AssignedLawyerResponse
                {
                    AssignmentId = ca.Id,
                    LawyerId = ca.LawyerId!.Value,
                    LawyerName = ca.Lawyer!.Name,
                    LawyerEmail = ca.Lawyer.Email,
                    LawyerPhone = ca.Lawyer.PhoneNumber,
                    BarNumber = ca.Lawyer.BarNumber,
                    OfficeName = ca.Lawyer.OfficeName,
                    Status = ca.Status,
                    Approved = ca.Approved,
                    AssignedAt = ca.AssignedAt
                })
                .ToListAsync(cancellationToken);

            return Success(assignments);
        }
    }
}
