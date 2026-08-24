using LegalFlow.Entities.Enums.Users;
using LegalFlow.Core.Features.Admin.Users.Results;
using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUsersStatisticsHandler
    : IRequestHandler<GetAdminUsersStatisticsQuery, GetAdminUsersStatisticsResponse>
    {

        private readonly UserManager<User> _userManager;


        public GetAdminUsersStatisticsHandler(
            UserManager<User> userManager)
        {
            _userManager = userManager;
        }



        public async Task<GetAdminUsersStatisticsResponse> Handle(
            GetAdminUsersStatisticsQuery request,
            CancellationToken cancellationToken)
        {


            // المعطّلين (المحذوفين) مش بيتحسبوا في الإحصائيات
            var users = _userManager.Users
                .Where(x => x.Status != UserStatus.Deactivated);



            var totalUsers = await users.CountAsync();



            var lawyers = (await _userManager
                .GetUsersInRoleAsync("Lawyer"))
                .Where(x => x.Status != UserStatus.Deactivated)
                .ToList();


            var clients = (await _userManager
                .GetUsersInRoleAsync("Client"))
                .Where(x => x.Status != UserStatus.Deactivated)
                .ToList();



            var newUsers = await users
                .Where(x =>
                    x.CreatedAt >= DateTime.Now.AddMonths(-1))
                .CountAsync();



            return new GetAdminUsersStatisticsResponse
            {
                TotalUsers = totalUsers,

                LawyersCount = lawyers.Count,

                ClientsCount = clients.Count,

                NewUsersCount = newUsers
            };

        }

    }
}
