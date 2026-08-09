using LegalFlow.Core.Features.Admin.Activity.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Activity.Queries
{
    public class GetAdminRecentActivitiesHandler
: IRequestHandler<GetAdminRecentActivitiesQuery,
List<GetAdminRecentActivitiesResponse>>
    {

        private readonly UserManager<User> _userManager;


        public GetAdminRecentActivitiesHandler(
        UserManager<User> userManager)
        {
            _userManager = userManager;
        }


        public async Task<List<GetAdminRecentActivitiesResponse>> Handle(
        GetAdminRecentActivitiesQuery request,
        CancellationToken cancellationToken)
        {


            var users = await _userManager.Users
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .ToListAsync();



            return users.Select(x => new GetAdminRecentActivitiesResponse
            {

                Title = $"تم تسجيل مستخدم جديد: {x.Name}",

                Icon = "lucideUserPlus",

                CreatedAt = x.CreatedAt


            }).ToList();



        }

    }
}
