using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.IRepository.UserFiles;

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


    public async Task<bool> DeleteByIdAndDocumentIdAsync(

        Guid documentId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        // 1. البحث عن السجل المطابق للـ Id والـ DocumentId والـ UserId
        var userFile = await _dbContext.UserFiles
            .FirstOrDefaultAsync(uf =>
                uf.DocumentId == documentId &&
                uf.UserId == userId,
                cancellationToken);

        // 2. إذا لم يتم العثور عليه نرجع false
        if (userFile == null)
        {
            return false;
        }

        // 3. مسحه من الـ DbContext
        _dbContext.UserFiles.Remove(userFile);

        // ملاحظة: يمكنك الاستدعاء هنا مباشرة أو ترك SaveChangesAsync للـ UnitOfWork
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}