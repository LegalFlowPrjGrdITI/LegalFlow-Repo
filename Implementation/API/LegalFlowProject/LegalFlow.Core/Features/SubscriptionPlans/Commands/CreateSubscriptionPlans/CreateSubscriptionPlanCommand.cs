using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionPlan;

public record CreateSubscriptionPlanCommand(
    string Name,
    decimal Price,
    int DailyAiQuota,
    long MaxFileSizeInBytes,
    long StorageLimitInBytes,
    bool IsLawyer
) : IRequest<Response<SubscriptionPlanDto>>;