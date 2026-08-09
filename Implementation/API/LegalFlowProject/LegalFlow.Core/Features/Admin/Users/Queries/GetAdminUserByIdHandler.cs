using LegalFlow.Core.Features.Admin.Users.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Queries
{
    public class GetAdminUserByIdHandler
: IRequestHandler<GetAdminUserByIdQuery,
Response<GetAdminUserByIdResponse>>
    {

        private readonly UserManager<User> _userManager;


        public GetAdminUserByIdHandler(
        UserManager<User> userManager)
        {
            _userManager = userManager;
        }


        public async Task<Response<GetAdminUserByIdResponse>> Handle(
        GetAdminUserByIdQuery request,
        CancellationToken cancellationToken)
        {


            var user =
            await _userManager.FindByIdAsync(request.Id);


            if (user == null)
            {
                return new Response<GetAdminUserByIdResponse>
                {
                    Succeeded = false,
                    Message = "User not found"
                };
            }


            var roles =
            await _userManager.GetRolesAsync(user);


            return new Response<GetAdminUserByIdResponse>
            {
                Succeeded = true,

                Data = new GetAdminUserByIdResponse
                {

                    Id = user.Id,

                    Name = user.Name,

                    Email = user.Email,

                    PhoneNumber = user.PhoneNumber,

                    Status = user.Status.ToString(),

                    CreatedAt = user.CreatedAt,

                    Role = roles.FirstOrDefault() ?? ""

                }

            };


        }

    }
}
