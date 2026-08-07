namespace LegalFlow.Infrastructure.IRepository.Auth;

public interface IRefreshTokenCleanupService
{
    Task CleanupAsync();
}