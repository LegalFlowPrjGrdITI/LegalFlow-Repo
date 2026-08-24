using LegalFlow.Entities.Enums.Users;
using LegalFlow.Core.Features.Admin.Users.Results;
using LegalFlow.Core.Features.ApplicationUser.Queries.Results;
using LegalFlow.Core.Wrappers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUsersPaginationHandler :
        IRequestHandler<GetAdminUsersPaginationQuery,
        PaginatedResult<GetAdminUsersPaginationResponse>>
    {

        private readonly UserManager<User> _userManager;


        public GetAdminUsersPaginationHandler(
            UserManager<User> userManager)
        {
            _userManager = userManager;
        }



        public async Task<PaginatedResult<GetAdminUsersPaginationResponse>> Handle(
            GetAdminUsersPaginationQuery request,
            CancellationToken cancellationToken)
        {

            var users = _userManager.Users.AsQueryable();

            // المستخدمين المعطّلين (المحذوفين) مبيظهروش في القائمة،
            // إلا لو الأدمن فلتر عليهم صراحةً
            if (!string.Equals(
                    request.Status,
                    nameof(UserStatus.Deactivated),
                    StringComparison.OrdinalIgnoreCase))
            {
                users = users.Where(x =>
                    x.Status != UserStatus.Deactivated);
            }



            if (!string.IsNullOrEmpty(request.Search))
            {
                users = users.Where(x =>
                    x.Name.Contains(request.Search) ||
                    x.Email.Contains(request.Search)
                );
            }



            if (!string.IsNullOrEmpty(request.Status))
            {
                users = users.Where(x =>
                    x.Status.ToString() == request.Status
                );
            }



            // Role filter
            if (!string.IsNullOrEmpty(request.Role))
            {
                var usersInRole =
                    await _userManager.GetUsersInRoleAsync(request.Role);

                var ids = usersInRole
                    .Select(x => x.Id)
                    .ToList();


                users = users.Where(x =>
                    ids.Contains(x.Id)
                );
            }



            var totalCount = await users.CountAsync();



            var data = await users
                .Skip(
                    (request.PageNumber - 1)
                    *
                    request.PageSize
                )
                .Take(request.PageSize)
                .Select(x => new GetAdminUsersPaginationResponse
                {

                    Id = x.Id,

                    Name = x.Name,

                    Email = x.Email,

                    PhoneNumber = x.PhoneNumber,

                    Status = x.Status.ToString(),

                    CreatedAt = x.CreatedAt,

                    LastLogin = x.LastLogin

                })
                .ToListAsync();



            foreach (var user in data)
            {

                var entity =
                    await _userManager.FindByIdAsync(
                        user.Id.ToString()
                    );


                var roles =
                    await _userManager.GetRolesAsync(entity);


                user.Role =
                    roles.FirstOrDefault() ?? "";

            }



            return PaginatedResult<GetAdminUsersPaginationResponse>
                .Success(
                    data,
                    totalCount,
                    request.PageNumber,
                    request.PageSize
                );

        }

    }
}