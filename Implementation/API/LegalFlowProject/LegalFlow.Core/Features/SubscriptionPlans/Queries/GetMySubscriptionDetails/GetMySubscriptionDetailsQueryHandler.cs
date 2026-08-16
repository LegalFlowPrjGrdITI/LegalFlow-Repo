using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMySubscriptionDetails;

public class GetMySubscriptionDetailsQueryHandler
    : ResponseHandler,
      IRequestHandler<
          GetMySubscriptionDetailsQuery,
          Response<MySubscriptionDetailsDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public GetMySubscriptionDetailsQueryHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<MySubscriptionDetailsDto>> Handle(
        GetMySubscriptionDetailsQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<MySubscriptionDetailsDto>(
                "يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        var subscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(
                    userId,
                    cancellationToken);

        if (subscription is null)
        {
            return NotFound<MySubscriptionDetailsDto>(
                "لا يوجد اشتراك نشط لهذا المستخدم.");
        }

        var today =
            DateOnly.FromDateTime(DateTime.UtcNow);

        var dailyUsage =
            await _repositoryManager.UsageRepository
                .GetDailyUsageAsync(
                    userId,
                    today,
                    cancellationToken);

        var aiUsedToday =
            dailyUsage?.RequestCount ?? 0;

        var dailyAiQuota =
            subscription.Plan.DailyAiQuota;

        var aiRemainingToday =
            Math.Max(
                dailyAiQuota - aiUsedToday,
                0);

        var storageUsed =
            await _repositoryManager.UserFileRepository
                .GetUserStorageUsedAsync(
                    userId,
                    cancellationToken);

        var storageRemaining =
            Math.Max(
                subscription.Plan.StorageLimitInBytes -
                storageUsed,
                0);

        var response = new MySubscriptionDetailsDto(
            subscription.Id,
            subscription.PlanId,
            subscription.Plan.Name,
            subscription.Plan.Price,
            subscription.Plan.IsLawyer,
            subscription.IsActive,
            subscription.AutoRenew,

            dailyAiQuota,
            aiUsedToday,
            aiRemainingToday,

            subscription.Plan.MaxFileSizeInBytes,
            subscription.Plan.StorageLimitInBytes,
            storageUsed,
            storageRemaining);

        return Success(response);
    }
}