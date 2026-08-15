using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Subscriptions;
using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Application.Services.Subscriptions;

public class SubscriptionService : ISubscriptionService
{
    private readonly IRepositoryManager _repositoryManager;

    public SubscriptionService(
        IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<IReadOnlyList<SubscriptionPlanDto>> GetPlansForUserTypeAsync(
        bool isLawyer,
        CancellationToken cancellationToken = default)
    {
        var plans = await _repositoryManager.SubscriptionRepository
            .GetActivePlansAsync(
                isLawyer,
                cancellationToken);

        return plans
            .Select(plan => new SubscriptionPlanDto(
                plan.Id,
                plan.Name,
                plan.Price,
                plan.DailyAiQuota,
                plan.MaxFileSizeInBytes,
                plan.StorageLimitInBytes,
                plan.IsActive,
                plan.IsLawyer))
            .ToList();
    }

    public async Task<UserSubscriptionDto?> GetUserActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var subscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(
                    userId,
                    cancellationToken);

        if (subscription is null)
            return null;

        return new UserSubscriptionDto(
            subscription.Id,
            subscription.UserId,
            subscription.PlanId,
            subscription.Plan.Name,
            subscription.StartDate,
            subscription.EndDate,
            subscription.IsActive,
            subscription.AutoRenew);
    }

    public async Task AssignPlanToUserAsync(
        Guid userId,
        Guid planId,
        bool isLawyer,
        CancellationToken cancellationToken = default)
    {
        // 1. Get selected plan
        var plan =
            await _repositoryManager.SubscriptionRepository
                .GetPlanForAssignmentAsync(
                    planId,
                    cancellationToken);

        if (plan is null)
        {
            throw new InvalidOperationException(
                "خطة الاشتراك غير موجودة.");
        }

        // 2. Plan must be active
        if (!plan.IsActive)
        {
            throw new InvalidOperationException(
                "خطة الاشتراك غير مفعّلة حالياً.");
        }

        // 3. Make sure plan belongs to correct user type
        if (plan.IsLawyer != isLawyer)
        {
            throw new InvalidOperationException(
                "خطة الاشتراك غير متاحة لنوع المستخدم الحالي.");
        }

        // 4. This method is only for Free plans
        if (plan.Price > 0)
        {
            throw new InvalidOperationException(
                "هذه الخطة مدفوعة، يرجى إتمام عملية الدفع أولاً.");
        }

        // 5. Start transaction
        await using var transaction =
            await _repositoryManager.BeginTransactionAsync();

        try
        {
            // 6. Deactivate current subscription
            await _repositoryManager.SubscriptionRepository
                .DeactivateCurrentSubscriptionAsync(
                    userId,
                    cancellationToken);

            // 7. Create Free subscription
            var subscription = new UserSubscription
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PlanId = plan.Id,
                StartDate = DateTime.UtcNow,
                IsActive = true,

                // Free plan doesn't auto-renew
                AutoRenew = false
            };

            await _repositoryManager.SubscriptionRepository
                .AddSubscriptionAsync(
                    subscription,
                    cancellationToken);

            // 8. Save
            await _repositoryManager.SaveChangesAsync();

            // 9. Commit
            await _repositoryManager.CommitAsync();
        }
        catch
        {
            await _repositoryManager.RollBackAsync();
            throw;
        }

    }
    public async Task AssignDefaultFreePlanAsync(
    Guid userId,
    bool isLawyer,
    CancellationToken cancellationToken = default)
    {
        // 1. التأكد إن المستخدم مش عنده اشتراك نشط بالفعل
        var currentSubscription =
            await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(
                    userId,
                    cancellationToken);

        if (currentSubscription is not null)
            return;

        // 2. الحصول على الخطة المجانية المناسبة لنوع المستخدم
        var freePlan =
            await _repositoryManager.SubscriptionRepository
                .GetFreePlanAsync(
                    isLawyer,
                    cancellationToken);

        if (freePlan is null)
        {
            throw new InvalidOperationException(
                "لا توجد خطة مجانية متاحة لهذا النوع من المستخدمين.");
        }

        // 3. إنشاء الاشتراك المجاني
        var subscription = new UserSubscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PlanId = freePlan.Id,
            StartDate = DateTime.UtcNow,
            IsActive = true,
            AutoRenew = false
        };

        await _repositoryManager.SubscriptionRepository
            .AddSubscriptionAsync(
                subscription,
                cancellationToken);

        // 4. حفظ التغييرات
        await _repositoryManager.SaveChangesAsync();
    }
}