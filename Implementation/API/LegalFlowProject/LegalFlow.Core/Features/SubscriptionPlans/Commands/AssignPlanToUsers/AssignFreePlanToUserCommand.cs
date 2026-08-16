using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.AssignPlanToUser;

public record AssignFreePlanToUserCommand(
    Guid PlanId)
    : IRequest<Response<UserSubscriptionDto>>;