
using LegalFlow.Infrastructure.IRepository.Chats.ClientAI;
using LegalFlow.Infrastructure.IRepository.Consultations;
using LegalFlow.Infrastructure.IRepository.Reviews;
using LegalFlow.Infrastructure.IRepository.Users;

namespace LegalFlow.Infrastructure.IRepository.Base;

public interface IRepositoryManager
{
    IUserRepository UserRepository { get; }
    ILawyerRepository LawyerRepository { get; }
    IRefreshTokenRepository RefreshTokenRepository { get; }
    ICaseRepository CaseRepository { get; }

    IClientRepository ClientRepository { get; }
    ICaseAssignmentRepository CaseAssignmentRepository { get; }
    ICasePartyRepository CasePartyRepository { get; }
    IClaimRepository ClaimRepository { get; }
    INotificationRepository NotificationRepository { get; }

    ICourtRepository CourtRepository { get; }
    ISessionRepository SessionRepository { get; }

    IConsultationRepository ConsultationRepository { get; }
    IConsultationFeeRepository ConsultationFeeRepository { get; }

    ICaseActivityRepository CaseActivityRepository { get; }

    ISpecializationRepository SpecializationRepository { get; }

    #region Documents

    IDocumentRepository DocumentRepository { get; }
    IDocumentCategoryRepository DocumentCategoryRepository { get; }


    #endregion


    #region Reviews
    IReviewRepository ReviewRepository { get; }
    #endregion

    //IConversationRepository ConversationRepository { get; }

    IClientMessageRepository ClientMessageRepository { get; }

    IMessageAttachmentRepository MessageAttachmentRepository { get; }

    // -------------------- Save Changes
    public Task SaveChangesAsync();

    // -------------------- Transaction
    public Task<IDbContextTransaction> BeginTransactionAsync();

    public Task CommitAsync();


    public Task RollBackAsync();

    #region Lawyer Chat With AI
    IConversationLawyerAIRepository ConversationLawyerAIRepository { get; }
    IConversationLawyerAIMessageRepository ConversationLawyerAIMessageRepository { get; }

    #endregion

    #region Chat Client AI
    IConversationClientAIRepository ConversationClientAI { get; }
    IClientDocumentRepository ClientDocument { get; }
    IConversationClientAIMessageRepository ConversationClientAIMessageRepository { get; }
    #endregion




}