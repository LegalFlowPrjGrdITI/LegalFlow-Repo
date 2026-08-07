using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Models;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Handlers
{
    public class GetAssignedClientsByCaseIdQueryHandler : ResponseHandler,
        IRequestHandler<GetAssignedClientsByCaseIdQuery, Response<List<AssignedClientResponse>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetAssignedClientsByCaseIdQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<AssignedClientResponse>>> Handle(GetAssignedClientsByCaseIdQuery request, CancellationToken cancellationToken)
        {
            var assignments = await _repositoryManager.CaseAssignmentRepository
                .GetTableNoTracking()
                .Where(ca => ca.CaseId == request.CaseId
                          && ca.RecipientType == RecipientType.Client
                          && ca.Status != AssignmentStatus.Rejected
                          && ca.Status != AssignmentStatus.Unassigned
                          && ca.Approved)
                .Select(ca => new AssignedClientResponse
                {
                    AssignmentId = ca.Id,
                    ClientId = ca.ClientId!.Value,
                    ClientName = ca.Client!.Name,
                    ClientEmail = ca.Client.Email,
                    ClientPhone = ca.Client.PhoneNumber,
                    Status = ca.Status,
                    Approved = ca.Approved,
                    AssignedAt = ca.AssignedAt
                })
                .ToListAsync(cancellationToken);

            return Success(assignments);
        }
    }
}
