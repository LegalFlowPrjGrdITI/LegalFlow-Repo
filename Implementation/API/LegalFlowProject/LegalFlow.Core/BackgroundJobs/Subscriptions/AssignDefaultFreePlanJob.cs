using LegalFlow.Application.IServices.Subscriptions;

namespace LegalFlow.Application.BackgroundJobs.Subscriptions;

public class AssignDefaultFreePlanJob
{
    private readonly ISubscriptionService _subscriptionService;

    public AssignDefaultFreePlanJob(
        ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    public async Task ExecuteAsync(
        Guid userId,
        bool isLawyer)
    {
        await _subscriptionService.AssignDefaultFreePlanAsync(
            userId,
            isLawyer);
    }
}