using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionCheckout;

public record CreateSubscriptionCheckoutCommand(
    Guid PlanId
) : IRequest<Response<SubscriptionCheckoutDto>>;