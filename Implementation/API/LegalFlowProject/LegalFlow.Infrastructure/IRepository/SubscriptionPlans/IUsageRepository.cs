using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Infrastructure.IRepository.Usage;

public interface IUsageRepository
{
    Task<UserDailyUsage?> GetDailyUsageAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task IncrementOrCreateDailyUsageAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task IncrementOrCreateDocumentAnalysisUsageAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
