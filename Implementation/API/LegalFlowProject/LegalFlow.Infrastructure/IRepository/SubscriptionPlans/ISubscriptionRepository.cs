using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Infrastructure.IRepository.Subscriptions;

public interface ISubscriptionRepository
{
    Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync(
        bool isLawyer,
        CancellationToken cancellationToken = default);

    Task<UserSubscription?> GetActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddSubscriptionAsync(
        UserSubscription subscription,
        CancellationToken cancellationToken = default);

    Task DeactivateCurrentSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    Task<SubscriptionPlan?> GetPlanByIdAsync(
        Guid planId,
        CancellationToken cancellationToken = default);

    Task AddPlanAsync(
    SubscriptionPlan plan,
    CancellationToken cancellationToken = default);

    Task<bool> PlanNameExistsExceptSelfAsync(
    Guid planId,
    string name,
    bool isLawyer,
    CancellationToken cancellationToken = default);
    Task<bool> HasSubscriptionsAsync(
    Guid planId,
    CancellationToken cancellationToken = default);

    Task<SubscriptionPlan?> GetPlanForUpdateAsync(
    Guid planId,
    CancellationToken cancellationToken = default);
    Task<SubscriptionPlan?> GetPlanForAssignmentAsync(
    Guid planId,
    CancellationToken cancellationToken = default);

    Task<SubscriptionPlan?> GetFreePlanAsync(
    bool isLawyer,
    CancellationToken cancellationToken = default);


}