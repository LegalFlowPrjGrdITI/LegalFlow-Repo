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

        var today = UsageClock.Today;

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

        var analysisUsedToday =
            dailyUsage?.DocumentAnalysisCount ?? 0;

        var dailyAnalysisQuota =
            subscription.Plan.DailyDocumentAnalysisQuota;

        var analysisRemainingToday =
            Math.Max(
                dailyAnalysisQuota - analysisUsedToday,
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

            dailyAnalysisQuota,
            analysisUsedToday,
            analysisRemainingToday,

            UsageClock.NextResetUtc());

        return Success(response);
    }
}