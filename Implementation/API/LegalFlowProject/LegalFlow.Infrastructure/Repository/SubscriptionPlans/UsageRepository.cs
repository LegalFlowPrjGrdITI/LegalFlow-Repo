using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.IRepository.Usage;
using Microsoft.Data.SqlClient;

namespace LegalFlow.Infrastructure.Repository.Usage;

public class UsageRepository
    : GenericRepository<UserDailyUsage>,
      IUsageRepository
{
    public UsageRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<UserDailyUsage?> GetDailyUsageAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserDailyUsages
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x =>
                    x.UserId == userId &&
                    x.Date == date,
                cancellationToken);
    }

    public async Task IncrementOrCreateDailyUsageAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        // ---------------------------------------------------------
        // 1. Try to increment the existing record atomically.
        // ---------------------------------------------------------

        var affectedRows =
            await _dbContext.UserDailyUsages
                .Where(x =>
                    x.UserId == userId &&
                    x.Date == date)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(
                        x => x.RequestCount,
                        x => x.RequestCount + 1),
                    cancellationToken);

        // Record already existed and was incremented successfully.
        if (affectedRows > 0)
            return;

        // ---------------------------------------------------------
        // 2. No record exists.
        // Try to create the first usage record for today.
        // ---------------------------------------------------------

        var usage = new UserDailyUsage
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = date,
            RequestCount = 1
        };

        try
        {
            await _dbContext.UserDailyUsages
                .AddAsync(
                    usage,
                    cancellationToken);

            await _dbContext.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateException ex)
            when (IsDuplicateKeyException(ex))
        {

            // Remove the failed entity from ChangeTracker.
            _dbContext.Entry(usage).State =
                EntityState.Detached;

            var retryAffectedRows =
                await _dbContext.UserDailyUsages
                    .Where(x =>
                        x.UserId == userId &&
                        x.Date == date)
                    .ExecuteUpdateAsync(
                        update => update.SetProperty(
                            x => x.RequestCount,
                            x => x.RequestCount + 1),
                        cancellationToken);

            // This should normally never happen.
            if (retryAffectedRows == 0)
                throw;
        }
    }

    private static bool IsDuplicateKeyException(
        DbUpdateException exception)
    {
        if (exception.InnerException is SqlException sqlException)
        {
            return sqlException.Number == 2601 ||
                   sqlException.Number == 2627;
        }

        return false;
    }
    public async Task IncrementOrCreateDocumentAnalysisUsageAsync(
Guid userId,
DateOnly date,
CancellationToken cancellationToken = default)
    {
        var affectedRows =
            await _dbContext.UserDailyUsages
                .Where(x =>
                    x.UserId == userId &&
                    x.Date == date)
                .ExecuteUpdateAsync(
                    update => update.SetProperty(
                        x => x.DocumentAnalysisCount,
                        x => x.DocumentAnalysisCount + 1),
                    cancellationToken);

        if (affectedRows > 0)
            return;

        var usage = new UserDailyUsage
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = date,
            RequestCount = 0,
            DocumentAnalysisCount = 1
        };

        try
        {
            await _dbContext.UserDailyUsages
                .AddAsync(usage, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (IsDuplicateKeyException(ex))
        {
            _dbContext.Entry(usage).State =
                EntityState.Detached;

            var retryAffectedRows =
                await _dbContext.UserDailyUsages
                    .Where(x =>
                        x.UserId == userId &&
                        x.Date == date)
                    .ExecuteUpdateAsync(
                        update => update.SetProperty(
                            x => x.DocumentAnalysisCount,
                            x => x.DocumentAnalysisCount + 1),
                        cancellationToken);

            if (retryAffectedRows == 0)
                throw;
        }
    }

}