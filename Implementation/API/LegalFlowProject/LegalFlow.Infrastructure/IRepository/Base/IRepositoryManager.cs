
 using LegalFlow.Infrastructure.IRepository.ClientChat;
using LegalFlow.Infrastructure.IRepository.Documents;

using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using Microsoft.EntityFrameworkCore.Storage;

namespace LegalFlow.Infrastructure.IRepository.Base;

public interface IRepositoryManager
{
    IRefreshTokenRepository RefreshTokenRepository { get; }
    ICaseRepository CaseRepository { get; }

    IClientRepository ClientRepository { get; }
    ICaseAssignmentRepository CaseAssignmentRepository { get; }
    ICasePartyRepository CasePartyRepository { get; }
    IClaimRepository ClaimRepository { get; }
    INotificationRepository NotificationRepository { get; }

    ICourtRepository CourtRepository { get; }
    ISessionRepository SessionRepository { get; }

    #region Documents

    IDocumentRepository DocumentRepository { get; }
    IDocumentCategoryRepository DocumentCategoryRepository { get; }

    ILawyerRepository LawyerRepository { get; }

    #endregion


    //IConversationRepository ConversationRepository { get; }

    IClientMessageRepository ClientMessageRepository { get; }

    IMessageAttachmentRepository MessageAttachmentRepository { get; }

    // -------------------- Save Changes
    public Task SaveChangesAsync();

    // -------------------- Transaction
    public  Task<IDbContextTransaction> BeginTransactionAsync();

    public  Task CommitAsync();


    public  Task RollBackAsync();

    #region Lawyer Chat With AI
    IConversationLawyerAIRepository ConversationLawyerAIRepository { get; }
    IConversationLawyerAIMessageRepository ConversationLawyerAIMessageRepository { get; }

    #endregion



    // -------------------- Save Changes 
    Task SaveChangesAsync();

    // -------------------- Transaction
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task CommitAsync();
    Task RollBackAsync();

}