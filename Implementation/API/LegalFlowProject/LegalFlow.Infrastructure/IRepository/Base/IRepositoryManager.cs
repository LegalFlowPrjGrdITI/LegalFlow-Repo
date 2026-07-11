using LegalFlow.Infrastructure.IRepository.Auth;

namespace LegalFlow.Infrastructure.IRepository.Base;

public interface IRepositoryManager
{
    IRefreshTokenRepository RefreshTokenRepository { get; }
    IDocumentRepository DocumentRepository { get; }



}