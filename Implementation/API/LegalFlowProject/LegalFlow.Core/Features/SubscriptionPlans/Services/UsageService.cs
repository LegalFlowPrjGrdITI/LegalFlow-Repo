using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Entities.Models.SubscriptionPlans;
using Microsoft.Extensions.Logging;

namespace LegalFlow.Application.Services.Usage;

public class UsageService : IUsageService
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogger<UsageService> _logger;

    public UsageService(
        IRepositoryManager repositoryManager,
        ISubscriptionService subscriptionService,
        ILogger<UsageService> logger)
    {
        _repositoryManager = repositoryManager;
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    /// <summary>
    /// بيرجّع الاشتراك النشط، ولو المستخدم مالوش اشتراك بيديله الخطة المجانية
    /// ويرجّعها. ده بيمنع إن مستخدم قديم أو حساب اتظبط غلط يتقفل عليه كل شيء
    /// برسالة "خلص رصيدك" وهو أصلاً مستخدمش حاجة.
    /// </summary>
    private async Task<UserSubscription?> GetOrCreateActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var subscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(userId, cancellationToken);

        if (subscription is not null)
            return subscription;

        // نحدد نوع المستخدم من الداتابيز مش من التوكن — أضمن
        var isLawyer = await _repositoryManager.LawyerRepository
            .GetTableNoTracking()
            .AnyAsync(l => l.Id == userId, cancellationToken);

        try
        {
            await _subscriptionService.AssignDefaultFreePlanAsync(
                userId,
                isLawyer,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل تعيين الخطة المجانية تلقائيًا للمستخدم {UserId}.", userId);
            return null;
        }

        return await _repositoryManager.SubscriptionRepository
            .GetActiveSubscriptionAsync(userId, cancellationToken);
    }

    public async Task<bool> CanUseAiAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // 1. جلب الاشتراك النشط (ولو مفيش بيتعمل واحد مجاني تلقائيًا)
        var subscription =
            await GetOrCreateActiveSubscriptionAsync(userId, cancellationToken);

        if (subscription is null)
            return false;

        // 2. جلب الحد اليومي من الخطة
        var allowedQuota =
            subscription.Plan.DailyAiQuota;

        // الخطة لا تسمح باستخدام AI
        if (allowedQuota <= 0)
            return false;

        // 3. جلب استخدام اليوم
        var today =
            UsageClock.Today;

        var dailyUsage =
            await _repositoryManager.UsageRepository
                .GetDailyUsageAsync(
                    userId,
                    today,
                    cancellationToken);

        // لم يستخدم AI اليوم
        if (dailyUsage is null)
            return true;

        // 4. التأكد من عدم تجاوز الحد
        return dailyUsage.RequestCount < allowedQuota;
    }

    public async Task RecordAiUsageAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var today =
            UsageClock.Today;
        await _repositoryManager.UsageRepository
            .IncrementOrCreateDailyUsageAsync(
                userId,
                today,
                cancellationToken);
    }

    


    public async Task<UserUsageStatusDto> GetUserUsageStatusAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        var subscription =
            await GetOrCreateActiveSubscriptionAsync(userId, cancellationToken);

        if (subscription is null)
        {
            return new UserUsageStatusDto(0, 0, 0, 0, 0, 0, UsageClock.NextResetUtc());
        }

        var plan = subscription.Plan;
        var today = UsageClock.Today;

        var dailyUsage = await _repositoryManager.UsageRepository
            .GetDailyUsageAsync(userId, today, cancellationToken);

        var aiUsed = dailyUsage?.RequestCount ?? 0;
        var analysisUsed = dailyUsage?.DocumentAnalysisCount ?? 0;

        return new UserUsageStatusDto(
            DailyQuota: plan.DailyAiQuota,
            RequestsUsedToday: aiUsed,
            RemainingRequests: Math.Max(0, plan.DailyAiQuota - aiUsed),

            DailyDocumentAnalysisQuota: plan.DailyDocumentAnalysisQuota,
            DocumentAnalysisUsedToday: analysisUsed,
            DocumentAnalysisRemaining: Math.Max(0, plan.DailyDocumentAnalysisQuota - analysisUsed),

            NextResetTimeUtc: UsageClock.NextResetUtc()
        );
    }

    

    public async Task RecordDocumentAnalysisAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var today =
            UsageClock.Today;

        await _repositoryManager.UsageRepository
            .IncrementOrCreateDocumentAnalysisUsageAsync(
                userId,
                today,
                cancellationToken);
    }

    public async Task<bool> CanAnalyzeDocumentAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var subscription =
            await GetOrCreateActiveSubscriptionAsync(userId, cancellationToken);

        if (subscription is null)
            return false;

        var allowedQuota =
            subscription.Plan.DailyDocumentAnalysisQuota;

        if (allowedQuota <= 0)
            return false;

        var today =
            UsageClock.Today;

        var dailyUsage =
            await _repositoryManager.UsageRepository
                .GetDailyUsageAsync(
                    userId,
                    today,
                    cancellationToken);

        if (dailyUsage is null)
            return true;

        return dailyUsage.DocumentAnalysisCount < allowedQuota;

    }




}