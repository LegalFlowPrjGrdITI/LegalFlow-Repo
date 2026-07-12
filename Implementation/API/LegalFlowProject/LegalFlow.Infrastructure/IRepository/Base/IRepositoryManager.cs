using LegalFlow.Infrastructure.IRepository.Documents;

namespace LegalFlow.Infrastructure.IRepository.Base;

public interface IRepositoryManager
{
    IRefreshTokenRepository RefreshTokenRepository { get; }

    #region Documents

    IDocumentRepository DocumentRepository { get; }
    IDocumentCategoryRepository DocumentCategoryRepository { get; }

    #endregion
}