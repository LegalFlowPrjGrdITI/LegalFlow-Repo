using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMyActiveSubscription;

public class GetMyActiveSubscriptionQueryHandler
    : ResponseHandler,
      IRequestHandler<
          GetMyActiveSubscriptionQuery,
          Response<UserSubscriptionDto?>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ISubscriptionService _subscriptionService;

    public GetMyActiveSubscriptionQueryHandler(
        ICurrentUserService currentUserService,
        ISubscriptionService subscriptionService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _currentUserService = currentUserService;
        _subscriptionService = subscriptionService;
    }

    public async Task<Response<UserSubscriptionDto?>> Handle(
        GetMyActiveSubscriptionQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<UserSubscriptionDto?>(
                "يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        var subscription =
            await _subscriptionService.GetUserActiveSubscriptionAsync(
                userId,
                cancellationToken);

        if (subscription is null)
        {
            return Success<UserSubscriptionDto?>(
                null);
        }

        return Success(subscription);
    }
}