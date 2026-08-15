using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Cases.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Cases.Queries
{
    public class GetLawyerDashboardCasesQueryHandler
:
IRequestHandler<
GetLawyerDashboardCasesQuery,
List<LawyerDashboardCaseResponse>>
    {

        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;


        public GetLawyerDashboardCasesQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }



        public async Task<List<LawyerDashboardCaseResponse>> Handle(
        GetLawyerDashboardCasesQuery request,
        CancellationToken cancellationToken)
        {

            var lawyerId = _currentUserService.UserId;


            return await _context.Cases

            .Where(c =>
            c.CaseAssignments
            .Any(a => a.LawyerId == lawyerId)
            )

            .OrderByDescending(c => c.CreatedAt)

            .Take(5)

            .Select(c => new LawyerDashboardCaseResponse
            {

                Id = c.Id,

                Number = c.Number,

                Status = (int)c.Status,

                CreatedAt = c.CreatedAt,

                Type = c.Type.ToString(),

                ClientName = c.CaseAssignments
    .Where(a => a.ClientId != null)
    .Select(a => a.Client!.Name)
    .FirstOrDefault()

            })

            .ToListAsync(cancellationToken);

        }

    }
}
