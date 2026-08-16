using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.DeactivateSubscriptionPlan;

public record DeactivateSubscriptionPlanCommand(
    Guid PlanId
) : IRequest<Response<SubscriptionPlanDto>>;