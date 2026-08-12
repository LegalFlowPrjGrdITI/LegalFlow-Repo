using LegalFlow.Entities.Enums.Users;
using MediatR;

namespace LegalFlow.Core.Features.Users.Commands.ChangeUserStatus;

internal class ChangeUserStatusHandler : IRequestHandler<ChangeUserStatusCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;

    public ChangeUserStatusHandler(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<Response<string>> Handle(ChangeUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _repositoryManager.UserRepository.GetByIdAsync(request.UserId);
        
        if (user is null)
        {
            return new Response<string>("User not found.");
        }

        // Optional: prevent unnecessary updates
        if (user.Status == request.Status)
        {
            return new Response<string>($"User is already {request.Status}.");
        }

        user.Status = request.Status;

        await _repositoryManager.UserRepository.UpdateAsync(user);
        await _repositoryManager.SaveChangesAsync();   

        return new Response<string>(
            $"User status changed to {request.Status} successfully.",true);
    }
}