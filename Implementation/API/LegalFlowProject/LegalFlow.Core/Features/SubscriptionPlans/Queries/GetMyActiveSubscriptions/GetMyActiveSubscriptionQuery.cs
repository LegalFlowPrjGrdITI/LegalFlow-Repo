using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMyActiveSubscription;

public record GetMyActiveSubscriptionQuery
    : IRequest<Response<UserSubscriptionDto?>>;