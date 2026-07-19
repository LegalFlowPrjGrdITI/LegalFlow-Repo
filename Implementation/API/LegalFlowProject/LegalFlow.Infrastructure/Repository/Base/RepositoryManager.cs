using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using LegalFlow.Infrastructure.Repository.Court;
using LegalFlow.Infrastructure.Repository.Documents;
using LegalFlow.Infrastructure.Repository.Lawyers;
using LegalFlow.Infrastructure.Repository.Session;
using Microsoft.EntityFrameworkCore.Storage;

namespace LegalFlow.Infrastructure.Repository.Base;

using LegalFlow.Infrastructure.IRepository.ClientChat;
using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.Repository.ClientChat;
using LegalFlow.Infrastructure.Repository.Court;
using LegalFlow.Infrastructure.Repository.Documents;
using LegalFlow.Infrastructure.Repository.Session;
using Microsoft.EntityFrameworkCore.Storage;


public class RepositoryManager : IRepositoryManager
{
    private readonly AppDbContext _dbContext;

    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    private readonly Lazy<ICaseRepository> _caseRepository;
    private readonly Lazy<IClientRepository> _clientRepository;
    private readonly Lazy<ICaseAssignmentRepository> _caseAssignmentRepository;
    private readonly Lazy<ICasePartyRepository> _casePartyRepository;
    private readonly Lazy<IClaimRepository> _claimRepository;
    private readonly Lazy<INotificationRepository> _notificationRepository;
    private readonly Lazy<ICourtRepository> _courtRepository;
    private readonly Lazy<ISessionRepository> _sessionRepository;
    //private readonly Lazy<IConversationRepository> _conversationRepository;
    private readonly Lazy<IClientMessageRepository> _clientMessageRepository;
    private readonly Lazy<IMessageAttachmentRepository> _messageAttachmentRepository;
    // public RepositoryManager(AppDbContext context);


    #region Laywer 

    #region Chat With AI
    private readonly Lazy<IConversationLawyerAIMessageRepository> _conversationLawyerAIMessageRepository;
    private readonly Lazy<IConversationLawyerAIRepository> _conversationLawyerAIRepository;
    #endregion

    #endregion



    #region Documents
    private readonly Lazy<IDocumentRepository> _documentRepository;

    private readonly Lazy<IDocumentCategoryRepository> _documentCategoryRepository;
    private readonly Lazy<ILawyerRepository> _lawyerRepository;
    private readonly AppDbContext context;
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

        //_conversationRepository = new Lazy<IConversationRepository>(() => new ConversationRepository(context));
        _clientMessageRepository = new Lazy<IClientMessageRepository>(() => new ClientMessageRepository(context));
        _messageAttachmentRepository = new Lazy<IMessageAttachmentRepository>(() => new MessageAttachmentRepository(context));

        #region Laywer 

        #region Chat With AI
        _conversationLawyerAIMessageRepository = new Lazy<IConversationLawyerAIMessageRepository>(() =>
        new ConversationLawyerAIMessageRepository(context));
        _conversationLawyerAIRepository = new Lazy<IConversationLawyerAIRepository>(() =>
        new ConversationLawyerAIRepository(context));

        #endregion

        #endregion

        #region Documents
        _documentRepository = new Lazy<IDocumentRepository>(() => new DocumentRepository(context));
        _documentCategoryRepository = new Lazy<IDocumentCategoryRepository>(() => new DocumentCategoryRepository(context));
        #endregion

        #region Lawyers
        _lawyerRepository = new Lazy<ILawyerRepository>(()=>new LawyerRepository(context));
        this.context = context;
        _lawyerRepository = new Lazy<ILawyerRepository>(() => new LawyerRepository(context));
        this._dbContext = context;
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

    #region Laywer 
    #region Chat With AI
    public IConversationLawyerAIMessageRepository ConversationLawyerAIMessageRepository =>
        _conversationLawyerAIMessageRepository.Value;
    public IConversationLawyerAIRepository ConversationLawyerAIRepository =>
        _conversationLawyerAIRepository.Value;
    #endregion

    #endregion


    #region Documents
    public IDocumentCategoryRepository DocumentCategoryRepository => _documentCategoryRepository.Value;
    #endregion

    #region LawyersProperty
    public ILawyerRepository LawyerRepository => _lawyerRepository.Value;

   // public IConversationRepository ConversationRepository => _conversationRepository.Value;

    public IClientMessageRepository ClientMessageRepository => _clientMessageRepository.Value;

    public IMessageAttachmentRepository MessageAttachmentRepository => _messageAttachmentRepository.Value;

    // -------------------- Save Changes
    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    // -------------------- Transaction
    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return await context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        await context.Database.CommitTransactionAsync();
    }

    public async Task RollBackAsync()
    {
        await context.Database.RollbackTransactionAsync();
    }

    #endregion



    // -------------------- Save Changes
    //public async Task SaveChangesAsync()
    //{
    //    await _dbContext.SaveChangesAsync();
    //}

    //// -------------------- Transaction
    //public async Task<IDbContextTransaction> BeginTransactionAsync()
    //{
    //    return await _dbContext.Database.BeginTransactionAsync();
    //}

    //public async Task CommitAsync()
    //{
    //    await _dbContext.Database.CommitTransactionAsync();
    //}

    //public async Task RollBackAsync()
    //{
    //    await _dbContext.Database.RollbackTransactionAsync();
    //}
}
