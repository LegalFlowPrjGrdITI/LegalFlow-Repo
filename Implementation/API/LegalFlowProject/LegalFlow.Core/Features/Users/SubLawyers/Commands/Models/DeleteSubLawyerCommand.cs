namespace LegalFlow.Core.Features.Users.SubLawyers.Commands.Models;

public class DeleteSubLawyerCommand : IRequest<Response<string>>
{
    public Guid Id { get; set; }

    public DeleteSubLawyerCommand(Guid id)
    {
        Id = id;
    }
}
