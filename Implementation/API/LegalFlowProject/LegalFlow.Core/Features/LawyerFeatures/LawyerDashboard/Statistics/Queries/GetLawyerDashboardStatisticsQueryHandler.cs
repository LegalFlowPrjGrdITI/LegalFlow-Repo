using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Statistics.Results;
using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Statistics.Queries
{
    public class GetLawyerDashboardStatisticsQueryHandler
        :
        IRequestHandler<
            GetLawyerDashboardStatisticsQuery,
            GetLawyerDashboardStatisticsResponse>
    {


        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;


        public GetLawyerDashboardStatisticsQueryHandler(
            AppDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }



        public async Task<GetLawyerDashboardStatisticsResponse> Handle(
            GetLawyerDashboardStatisticsQuery request,
            CancellationToken cancellationToken)
        {
            var lawyerId = _currentUserService.UserId;


            var today = DateOnly.FromDateTime(
                DateTime.Today
            );



            var activeCasesCount =
                await _context.Cases
                .CountAsync(
                    x =>x.Status == CaseStatus.Active && x.CaseAssignments.Any(a => a.LawyerId == lawyerId),
                    cancellationToken
                );



            var wonCasesCount =
                await _context.Cases
                .CountAsync(
                    x =>
x.Status == CaseStatus.Won &&
x.CaseAssignments.Any(a => a.LawyerId == lawyerId),
                    cancellationToken
                );



            var upcomingSessionsCount =
    await _context.Sessions
    .CountAsync(
        x =>
            x.StartAt >= DateTime.Now &&
            x.Case.CaseAssignments
            .Any(a => a.LawyerId == lawyerId),
        cancellationToken
    );



            var lastThreeDays =
                DateTime.Now.AddDays(-3);



            var newDocumentsCount =
    await _context.Documents
    .CountAsync(
        x =>
        x.CreatedAt >= lastThreeDays &&
        x.Case != null &&
        x.Case.CaseAssignments
        .Any(a => a.LawyerId == lawyerId),
        cancellationToken
    );




            return new GetLawyerDashboardStatisticsResponse
            {

                ActiveCasesCount = activeCasesCount,

                WonCasesCount = wonCasesCount,

                UpcomingSessionsCount = upcomingSessionsCount,

                NewDocumentsCount = newDocumentsCount

            };


        }


    }

}
