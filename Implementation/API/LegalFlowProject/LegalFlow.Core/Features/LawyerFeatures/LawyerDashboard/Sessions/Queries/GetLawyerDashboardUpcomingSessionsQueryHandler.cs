using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Sessions.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Sessions.Queries
{
    public class GetLawyerDashboardUpcomingSessionsQueryHandler
:
IRequestHandler<
GetLawyerDashboardUpcomingSessionsQuery,
List<LawyerDashboardSessionResponse>>
    {

        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;


        public GetLawyerDashboardUpcomingSessionsQueryHandler(
            AppDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }



        public async Task<List<LawyerDashboardSessionResponse>> Handle(
            GetLawyerDashboardUpcomingSessionsQuery request,
            CancellationToken cancellationToken)
        {


            var lawyerId = _currentUserService.UserId;


            var now = DateTime.Now;


            return await _context.Sessions
.Where(s =>
    s.Case.CaseAssignments
    .Any(a => a.LawyerId == lawyerId)
    &&
    s.StartAt >= now
)
.OrderBy(s => s.StartAt)
.Take(5)
.Select(s => new LawyerDashboardSessionResponse
{
    Id = s.Id,
    Number = s.Number,
    Title = s.Title,
    Date = s.Date,
    StartAt = s.StartAt,
    Location = s.Location,
    CaseNumber = s.Case.Number,
    ClientName = s.Case.CaseAssignments
        .Where(a => a.ClientId != null)
        .Select(a => a.Client!.Name)
        .FirstOrDefault()
})
.ToListAsync(cancellationToken);

        }

    }
}
