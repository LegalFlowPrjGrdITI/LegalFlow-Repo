using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMySubscriptionDetails;

public record GetMySubscriptionDetailsQuery
    : IRequest<Response<MySubscriptionDetailsDto>>;