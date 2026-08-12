using LegalFlow.Entities.Enums.Users;
using MediatR;

namespace LegalFlow.Core.Features.Users.Commands.ChangeUserStatus;

public class ChangeUserStatusCommand : IRequest<Response<string>>
{
    public Guid UserId { get; set; }
    public UserStatus Status { get; set; }
}