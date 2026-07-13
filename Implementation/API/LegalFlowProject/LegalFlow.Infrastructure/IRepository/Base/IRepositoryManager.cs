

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
    IDocumentRepository DocumentRepository { get; }
    ICourtRepository CourtRepository { get; }
    ISessionRepository SessionRepository { get; }
}