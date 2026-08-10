
using LegalFlow.Core.Features.Cases.Queries.Models;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.Cases.Queries.Handlers;

public class GetMyActiveCasesQueryHandler : ResponseHandler,
    IRequestHandler<GetMyActiveCasesQuery, Response<List<GetMyActiveCasesResponse>>>
{
    private readonly AppDbContext _context;

    public GetMyActiveCasesQueryHandler(
        AppDbContext context,
        IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _context = context;
    }

    public async Task<Response<List<GetMyActiveCasesResponse>>> Handle(GetMyActiveCasesQuery request, CancellationToken cancellationToken)
    {
        var activeCases = await _context.CaseAssignments
            .Where(a => a.LawyerId == request.LawyerId
                     && (a.Status == AssignmentStatus.Active || a.Status == AssignmentStatus.Approved))
            .Select(a => new GetMyActiveCasesResponse
            {
                CaseId = a.CaseId,
                Title = a.Case.Title,
                AssignedAt = a.AssignedAt
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Success(activeCases);
    }
}