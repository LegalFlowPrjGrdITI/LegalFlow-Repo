using LegalFlow.Core.Features.Admin.Users.Commands.Models;
using LegalFlow.Entities.Enums.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Admin.Users.Commands.Handlers
{
    public class UpdateAdminUserCommandHandler :
        IRequestHandler<UpdateAdminUserCommand, Response<string>>
    {

        private readonly UserManager<User> _userManager;


        public UpdateAdminUserCommandHandler(
            UserManager<User> userManager)
        {
            _userManager = userManager;
        }



        public async Task<Response<string>> Handle(
            UpdateAdminUserCommand request,
            CancellationToken cancellationToken)
        {

            var user = await _userManager.FindByIdAsync(request.Id);


            if (user == null)
            {
                return new Response<string>
                {
                    Succeeded = false,
                    Message = "User not found"
                };
            }



            user.Name = request.Name;

            user.PhoneNumber = request.PhoneNumber;



            // Update Status
            if (!string.IsNullOrEmpty(request.Status))
            {
                user.Status = Enum.Parse<UserStatus>(request.Status);
            }



            // Update Role
            if (!string.IsNullOrEmpty(request.Role))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);

                await _userManager.RemoveFromRolesAsync(
                    user,
                    currentRoles
                );


                await _userManager.AddToRoleAsync(
                    user,
                    request.Role
                );
            }



            await _userManager.UpdateAsync(user);



            return new Response<string>
            {
                Succeeded = true,
                Data = "User updated successfully"
            };

        }

    }
}