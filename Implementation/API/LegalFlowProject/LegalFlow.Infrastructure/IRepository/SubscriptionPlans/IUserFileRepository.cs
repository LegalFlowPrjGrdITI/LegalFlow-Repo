using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Infrastructure.IRepository.UserFiles;

public interface IUserFileRepository : IGenericRepository<UserFile>
{
    Task<long> GetUserStorageUsedAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddUserFileAsync(
        UserFile userFile,
        CancellationToken cancellationToken = default);

    // دالة الحذف الجديدة بواسطة Id و DocumentId
    Task<bool> DeleteByIdAndDocumentIdAsync(
        Guid documentId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
}