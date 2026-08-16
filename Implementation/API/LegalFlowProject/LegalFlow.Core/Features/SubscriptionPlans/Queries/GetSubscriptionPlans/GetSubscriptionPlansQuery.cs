using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetPlans;

public record GetSubscriptionPlansQuery
    : IRequest<Response<IReadOnlyList<SubscriptionPlanDto>>>;