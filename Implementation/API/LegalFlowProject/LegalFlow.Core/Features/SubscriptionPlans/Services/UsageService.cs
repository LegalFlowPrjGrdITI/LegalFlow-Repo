using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Usage;

namespace LegalFlow.Application.Services.Usage;

public class UsageService : IUsageService
{
    private readonly IRepositoryManager _repositoryManager;

    public UsageService(
        IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<bool> CanUseAiAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        // 1. جلب الاشتراك النشط
        var subscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(
                    userId,
                    cancellationToken);

        // لا يوجد اشتراك نشطَ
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
            DateOnly.FromDateTime(DateTime.UtcNow);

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

    public async Task RecordAiUsageAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var today =
            DateOnly.FromDateTime(DateTime.UtcNow);

        // تسجيل الاستخدام يتم بالكامل داخل Repository
        // بشكل Atomic لتجنب Race Conditions.
        await _repositoryManager.UsageRepository
            .IncrementOrCreateDailyUsageAsync(
                userId,
                today,
                cancellationToken);
    }

    public async Task<(bool CanUpload, string? Message)> CanUploadFileAsync(
        Guid userId,
        long newFileSizeInBytes,
        CancellationToken cancellationToken = default)
    {
        // 1. التأكد من أن حجم الملف صحيح
        if (newFileSizeInBytes <= 0)
        {
            return (
                false,
                "حجم الملف غير صالح.");
        }

        // 2. جلب الاشتراك النشط
        var subscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(
                    userId,
                    cancellationToken);

        if (subscription is null)
        {
            return (
                false,
                "لا يوجد اشتراك نشط لهذا المستخدم.");
        }

        var plan = subscription.Plan;

        // 3. التأكد من أن حجم الملف لا يتجاوز الحد الأقصى
        if (newFileSizeInBytes > plan.MaxFileSizeInBytes)
        {
            var maxMb =
                Math.Round(
                    plan.MaxFileSizeInBytes /
                    (1024.0 * 1024.0),
                    2);

            return (
                false,
                $"حجم الملف يتجاوز الحد الأقصى المسموح به للملف الواحد في خطتك وهو {maxMb} ميجابايت.");
        }

        // 4. حساب المساحة المستخدمة حاليًا
        var usedStorage =
            await _repositoryManager.UserFileRepository
                .GetUserStorageUsedAsync(
                    userId,
                    cancellationToken);

        // 5. التأكد من وجود مساحة كافية
        if (usedStorage + newFileSizeInBytes >
            plan.StorageLimitInBytes)
        {
            var storageLimitMb =
                Math.Round(
                    plan.StorageLimitInBytes /
                    (1024.0 * 1024.0),
                    2);

            return (
                false,
                $"لا توجد مساحة تخزينية كافية لرفع الملف. الحد الأقصى لمساحتك التخزينية هو {storageLimitMb} ميجابايت.");
        }

        return (true, null);
    }


    public async Task<UserUsageStatusDto> GetUserUsageStatusAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        var subscription = await _repositoryManager.SubscriptionRepository
            .GetActiveSubscriptionAsync(userId, cancellationToken);

        if (subscription is null)
        {
            return new UserUsageStatusDto(0, 0, 0, 0, 0, 0, DateTime.UtcNow.AddDays(1));
        }

        var plan = subscription.Plan;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var dailyUsage = await _repositoryManager.UsageRepository
            .GetDailyUsageAsync(userId, today, cancellationToken);

        var usedCount = dailyUsage?.RequestCount ?? 0;
        var remaining = Math.Max(0, plan.DailyAiQuota - usedCount);

        var usedStorage = await _repositoryManager.UserFileRepository
            .GetUserStorageUsedAsync(userId, cancellationToken);

        // حساب موعد تجديد الكوتا (منتصف الليل القادم UTC)
        var nextResetTime = DateTime.UtcNow.Date.AddDays(1);

        return new UserUsageStatusDto(
            DailyQuota: plan.DailyAiQuota,
            RequestsUsedToday: usedCount,
            RemainingRequests: remaining,
            MaxFileSizeInBytes: plan.MaxFileSizeInBytes,
            StorageLimitInBytes: plan.StorageLimitInBytes,
            UsedStorageInBytes: usedStorage,
            NextResetTimeUtc: nextResetTime
        );
    }







}