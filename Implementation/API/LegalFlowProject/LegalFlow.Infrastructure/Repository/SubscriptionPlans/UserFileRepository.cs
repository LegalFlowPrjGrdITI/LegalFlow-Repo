using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.IRepository.UserFiles;
using LegalFlow.Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace LegalFlow.Infrastructure.Repository.UserFiles;

public class UserFileRepository : GenericRepository<UserFile>, IUserFileRepository
{
    public UserFileRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<long> GetUserStorageUsedAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserFiles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => (long?)x.FileSizeBytes)
            .SumAsync(cancellationToken) ?? 0;
    }

    public async Task AddUserFileAsync(
        UserFile userFile,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.UserFiles.AddAsync(userFile, cancellationToken);
    }
}