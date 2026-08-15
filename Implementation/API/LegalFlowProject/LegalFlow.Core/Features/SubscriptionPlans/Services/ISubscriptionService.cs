using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.IServices.Subscriptions;

public interface ISubscriptionService
{
    Task<IReadOnlyList<SubscriptionPlanDto>> GetPlansForUserTypeAsync(
        bool isLawyer,
        CancellationToken cancellationToken = default);

    Task<UserSubscriptionDto?> GetUserActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AssignPlanToUserAsync(
        Guid userId,
        Guid planId,
        bool isLawyer,
        CancellationToken cancellationToken = default);
    Task AssignDefaultFreePlanAsync(
    Guid userId,
    bool isLawyer,
    CancellationToken cancellationToken = default);
}