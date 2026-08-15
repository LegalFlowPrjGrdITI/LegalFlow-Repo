using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.Users.SubLawyers.Commands.Models;

public class ChangeSubLawyerStatusCommand : IRequest<Response<string>>
{
    public Guid Id { get; set; }
    public UserStatus Status { get; set; }
}