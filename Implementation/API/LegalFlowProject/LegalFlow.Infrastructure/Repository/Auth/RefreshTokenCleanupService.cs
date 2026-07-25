namespace LegalFlow.Infrastructure.Repository.Auth;

public class RefreshTokenCleanupService : IRefreshTokenCleanupService
{
    private readonly IRepositoryManager _repositoryManager;

    public RefreshTokenCleanupService(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }
    public async Task CleanupAsync()
    {
        var tokens = await _repositoryManager.RefreshTokenRepository
            .GetTableAsTracking()
            .Where(x => x.ExpiresAt < DateTime.UtcNow.AddDays(-30))
            .ToListAsync();

        if (!tokens.Any())
            return;

        await _repositoryManager.RefreshTokenRepository.DeleteRangeAsync(tokens);
        await _repositoryManager.SaveChangesAsync();
    }
}