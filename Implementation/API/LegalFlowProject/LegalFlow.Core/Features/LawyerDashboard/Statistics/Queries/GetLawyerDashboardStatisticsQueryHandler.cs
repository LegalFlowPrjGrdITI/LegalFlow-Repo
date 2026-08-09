using LegalFlow.Core.Features.LawyerDashboard.Statistics.Results;
using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerDashboard.Statistics.Queries
{
    public class GetLawyerDashboardStatisticsQueryHandler
        :
        IRequestHandler<
            GetLawyerDashboardStatisticsQuery,
            GetLawyerDashboardStatisticsResponse>
    {


        private readonly AppDbContext _context;


        public GetLawyerDashboardStatisticsQueryHandler(
            AppDbContext context)
        {
            _context = context;
        }



        public async Task<GetLawyerDashboardStatisticsResponse> Handle(
            GetLawyerDashboardStatisticsQuery request,
            CancellationToken cancellationToken)
        {


            var today = DateOnly.FromDateTime(
                DateTime.Today
            );



            var activeCasesCount =
                await _context.Cases
                .CountAsync(
                    x => x.Status == CaseStatus.Active,
                    cancellationToken
                );



            var wonCasesCount =
                await _context.Cases
                .CountAsync(
                    x => x.Status == CaseStatus.Won,
                    cancellationToken
                );



            var upcomingSessionsCount =
                await _context.Sessions
                .CountAsync(
                    x => x.Date >= today,
                    cancellationToken
                );



            var lastThreeDays =
                DateTime.Now.AddDays(-3);



            var newDocumentsCount =
                await _context.Documents
                .CountAsync(
                    x => x.CreatedAt >= lastThreeDays,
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
