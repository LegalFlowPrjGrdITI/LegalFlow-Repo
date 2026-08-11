
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Admin.Commands.Models;

public class ChangeUserStatusCommand : IRequest<Response<string>>
{
    public Guid UserId { get; set; }
    public UserStatus NewStatus { get; set; }
}