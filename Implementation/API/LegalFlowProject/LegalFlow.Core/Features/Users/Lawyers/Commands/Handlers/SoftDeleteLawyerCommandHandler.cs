using MediatR;

namespace LegalFlow.Core.Features.Users.Lawyers.Commands;

internal class SoftDeleteLawyerCommandHandler : IRequestHandler<SoftDeleteLawyerCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;

    public SoftDeleteLawyerCommandHandler(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<Response<string>> Handle(SoftDeleteLawyerCommand request, CancellationToken cancellationToken)
    {
        var user = await _repositoryManager.UserRepository.GetByIdAsync(request.LawyerId);

        if (user is null)
        {
            return new Response<string>("Lawyer not found.");
        }

        //if (user.IsDeleted)
        //{
        //    return new Response<string>("Lawyer is already deleted.");
        //}

        //user.IsDeleted = true;

        await _repositoryManager.UserRepository.UpdateAsync(user);
        await _repositoryManager.SaveChangesAsync();

        return new Response<string>("Lawyer deleted successfully.", true);
    }
}
