
﻿using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.IRepository.Lawyers;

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
}