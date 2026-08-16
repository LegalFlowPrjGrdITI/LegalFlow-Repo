using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.UpdateSubscriptionPlan;

public record UpdateSubscriptionPlanCommand(
    Guid PlanId,
    string Name,
    decimal Price,
    int DailyAiQuota,
    long MaxFileSizeInBytes,
    long StorageLimitInBytes,
    bool IsLawyer,
    bool IsActive
) : IRequest<Response<SubscriptionPlanDto>>;