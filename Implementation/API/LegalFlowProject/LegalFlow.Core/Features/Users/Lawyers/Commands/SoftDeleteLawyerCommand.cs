namespace LegalFlow.Core.Features.Users.Lawyers.Commands;

public class SoftDeleteLawyerCommand : IRequest<Response<string>>
{
    public Guid LawyerId { get; set; }

    public SoftDeleteLawyerCommand(Guid lawyerId)
    {
        LawyerId = lawyerId;
    }
}
