using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.IRepository.Subscriptions;
using LegalFlow.Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace LegalFlow.Infrastructure.Repository.Subscriptions;

public class SubscriptionRepository : GenericRepository<SubscriptionPlan>, ISubscriptionRepository
{
    public SubscriptionRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<SubscriptionPlan>> GetActivePlansAsync(
        bool isLawyer,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .Where(x => x.IsActive && x.IsLawyer == isLawyer)
            .OrderBy(x => x.Price)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// يجلب الاشتراك النشط للمستخدم.
    /// تم إزالة AsNoTracking() للسماح للتغييرات (مثل التحديث أو الإلغاء) بالاستمرار عبر Change Tracker.
    /// </summary>
    public async Task<UserSubscription?> GetActiveSubscriptionAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserSubscriptions
            .Include(x => x.Plan)
            .FirstOrDefaultAsync(
                x => x.UserId == userId && x.IsActive,
                cancellationToken);
    }

    public async Task AddSubscriptionAsync(
        UserSubscription subscription,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.UserSubscriptions.AddAsync(subscription, cancellationToken);
    }
    public async Task<SubscriptionPlan?> GetPlanByIdAsync(
        Guid planId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == planId,
                cancellationToken);
    }
    public async Task DeactivateCurrentSubscriptionAsync(
       Guid userId,
       CancellationToken cancellationToken = default)
    {
        await _dbContext.UserSubscriptions
            .Where(x =>
                x.UserId == userId &&
                x.IsActive)
            .ExecuteUpdateAsync(
                update => update
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.EndDate, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task AddPlanAsync(
    SubscriptionPlan plan,
    CancellationToken cancellationToken = default)
    {
        await _dbContext.SubscriptionPlans
            .AddAsync(
                plan,
                cancellationToken);
    }
    public async Task<bool> PlanNameExistsExceptSelfAsync(
    Guid planId,
    string name,
    bool isLawyer,
    CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();

        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .AnyAsync(
                x =>
                    x.Id != planId &&
                    x.Name == normalizedName &&
                    x.IsLawyer == isLawyer,
                cancellationToken);
    }
    public async Task<bool> HasSubscriptionsAsync(
    Guid planId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserSubscriptions
            .AsNoTracking()
            .AnyAsync(
                x => x.PlanId == planId,
                cancellationToken);
    }
    public async Task<SubscriptionPlan?> GetPlanForUpdateAsync(
    Guid planId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.SubscriptionPlans
            .FirstOrDefaultAsync(
                x => x.Id == planId,
                cancellationToken);
    }
    public async Task<SubscriptionPlan?> GetPlanForAssignmentAsync(
    Guid planId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == planId,
                cancellationToken);
    }
    public async Task<SubscriptionPlan?> GetFreePlanAsync(
    bool isLawyer,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.SubscriptionPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.IsActive &&
                    x.IsLawyer == isLawyer &&
                    x.Price == 0,
                cancellationToken);
    }

}