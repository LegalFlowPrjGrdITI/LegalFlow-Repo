
using LegalFlow.Core.Features.CaseAssignments.Commands.Models;
using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseAssignments.Commands.Handlers;

public class UnassignLawyerCommandHandler : ResponseHandler,
    IRequestHandler<UnassignLawyerCommand, Response<string>>
{
    private readonly AppDbContext _context; 

    public UnassignLawyerCommandHandler(
        AppDbContext context,
        IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _context = context;
    }

    public async Task<Response<string>> Handle(UnassignLawyerCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _context.CaseAssignments
            .FirstOrDefaultAsync(a => a.CaseId == request.CaseId
                                   && a.LawyerId == request.LawyerId
                                   && (a.Status == AssignmentStatus.Active || a.Status == AssignmentStatus.Approved),
                                   cancellationToken);

        if (assignment == null)
            return NotFound<string>("لا يوجد تعيين نشط لهذا المحامي على هذه القضية.");

        assignment.Status = AssignmentStatus.Unassigned;
        assignment.UnassignedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Success("تم سحب القضية من المحامي بنجاح.");
    }
}