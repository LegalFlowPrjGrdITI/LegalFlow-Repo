

// ﻿using LegalFlow.Infrastructure.IRepository.Documents;
// using LegalFlow.Infrastructure.Repository.Documents;

﻿using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using LegalFlow.Infrastructure.Repository.Documents;
using LegalFlow.Infrastructure.Repository.Lawyers;


namespace LegalFlow.Infrastructure.Repository.Base;

using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.Repository.Court;
using LegalFlow.Infrastructure.Repository.Documents;
using LegalFlow.Infrastructure.Repository.Session;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    private readonly Lazy<ICaseRepository> _caseRepository;
    private readonly Lazy<IClientRepository> _clientRepository;
    private readonly Lazy<ICaseAssignmentRepository> _caseAssignmentRepository;
    private readonly Lazy<ICasePartyRepository> _casePartyRepository;
    private readonly Lazy<IClaimRepository> _claimRepository;
    private readonly Lazy<INotificationRepository> _notificationRepository;
    private readonly Lazy<ICourtRepository> _courtRepository;
    private readonly Lazy<ISessionRepository> _sessionRepository;
    // public RepositoryManager(AppDbContext context);


    #region Documents
    private readonly Lazy<IDocumentRepository> _documentRepository;

    private readonly Lazy<IDocumentCategoryRepository> _documentCategoryRepository;
    private readonly Lazy<ILawyerRepository> _lawyerRepository;
    #endregion

    public RepositoryManager(AppDbContext context, QdrantClient _client)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));
        _caseRepository = new Lazy<ICaseRepository>(() => new CaseRepository(context));
        _clientRepository = new Lazy<IClientRepository>(() => new ClientRepository(context));
        _caseAssignmentRepository = new Lazy<ICaseAssignmentRepository>(() => new CaseAssignmentRepository(context));
        _casePartyRepository = new Lazy<ICasePartyRepository>(() => new CasePartyRepository(context));
        _claimRepository = new Lazy<IClaimRepository>(() => new ClaimRepository(context));
        _notificationRepository = new Lazy<INotificationRepository>(() => new NotificationRepository(context));
        _courtRepository = new Lazy<ICourtRepository>(() => new CourtRepository(context));
        _sessionRepository = new Lazy<ISessionRepository>(() => new SessionRepository(context));


        #region Documents
        _documentRepository = new Lazy<IDocumentRepository>(() => new DocumentRepository(context));
        _documentCategoryRepository = new Lazy<IDocumentCategoryRepository>(() => new DocumentCategoryRepository(context));
        #endregion

        #region Lawyers
        _lawyerRepository = new Lazy<ILawyerRepository>(()=>new LawyerRepository(context));
        #endregion
    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;
    public ICaseRepository CaseRepository => _caseRepository.Value;
    public IClientRepository ClientRepository => _clientRepository.Value;
    public ICaseAssignmentRepository CaseAssignmentRepository => _caseAssignmentRepository.Value;
    public ICasePartyRepository CasePartyRepository => _casePartyRepository.Value;
    public IClaimRepository ClaimRepository => _claimRepository.Value;
    public INotificationRepository NotificationRepository => _notificationRepository.Value;
    public IDocumentRepository DocumentRepository => _documentRepository.Value;
    public ICourtRepository CourtRepository => _courtRepository.Value;
    public ISessionRepository SessionRepository => _sessionRepository.Value;




    #region Documents
    public IDocumentCategoryRepository DocumentCategoryRepository => _documentCategoryRepository.Value;
    #endregion

    #region LawyersProperty
    public ILawyerRepository LawyerRepository => _lawyerRepository.Value;
    #endregion
}
