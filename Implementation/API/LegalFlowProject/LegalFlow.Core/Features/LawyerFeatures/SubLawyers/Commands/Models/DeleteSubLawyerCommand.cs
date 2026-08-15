namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Models;

public class DeleteSubLawyerCommand : IRequest<Response<string>>
{
    public Guid Id { get; set; }

    public DeleteSubLawyerCommand(Guid id)
    {
        Id = id;
    }
}
