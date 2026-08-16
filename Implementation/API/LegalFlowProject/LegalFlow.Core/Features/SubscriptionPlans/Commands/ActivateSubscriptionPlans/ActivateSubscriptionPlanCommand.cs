using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.ActivateSubscriptionPlan;

public record ActivateSubscriptionPlanCommand(
    Guid PlanId
) : IRequest<Response<SubscriptionPlanDto>>;