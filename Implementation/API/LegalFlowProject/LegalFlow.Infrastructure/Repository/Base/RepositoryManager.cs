
using LegalFlow.Infrastructure.IRepository.Chats.ClientAI;
using LegalFlow.Infrastructure.IRepository.Consultations;
using LegalFlow.Infrastructure.IRepository.Invoices;
using LegalFlow.Infrastructure.IRepository.Reviews;
using LegalFlow.Infrastructure.IRepository.Subscriptions;
using LegalFlow.Infrastructure.IRepository.Usage;
using LegalFlow.Infrastructure.IRepository.UserFiles;
using LegalFlow.Infrastructure.IRepository.Users;
using LegalFlow.Infrastructure.Repositories;
using LegalFlow.Infrastructure.Repository.Chats.ClientAI;
using LegalFlow.Infrastructure.Repository.Clients;
using LegalFlow.Infrastructure.Repository.Consultations;
using LegalFlow.Infrastructure.Repository.Invoices;
using LegalFlow.Infrastructure.Repository.Reviews;
using LegalFlow.Infrastructure.Repository.Specializations;
using LegalFlow.Infrastructure.Repository.Subscriptions;
using LegalFlow.Infrastructure.Repository.Usage;
using LegalFlow.Infrastructure.Repository.UserFiles;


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
    private readonly Lazy<ICaseActivityRepository> _caseActivityRepository;
    private readonly Lazy<IClientMessageRepository> _clientMessageRepository;
    private readonly Lazy<IMessageAttachmentRepository> _messageAttachmentRepository;

    private readonly Lazy<IConversationLawyerAIMessageRepository> _conversationLawyerAIMessageRepository;
    private readonly Lazy<IConversationLawyerAIRepository> _conversationLawyerAIRepository;

    private readonly Lazy<IDocumentRepository> _documentRepository;
    private readonly Lazy<IDocumentCategoryRepository> _documentCategoryRepository;
    private readonly Lazy<ILawyerRepository> _lawyerRepository;

    private readonly Lazy<IConsultationRepository> _consultationRepository;
    private readonly Lazy<IConsultationFeeRepository> _consultationFeeRepository;

    private readonly Lazy<ISpecializationRepository> _specializationRepository;
    private readonly Lazy<IReviewRepository> _reviewRepository;

    public IReviewRepository ReviewRepository => _reviewRepository.Value;

    private readonly Lazy<IUserRepository> _userRepository;

    #region Chat Client AI
    // Lazy initialization fields
    private readonly Lazy<IConversationClientAIRepository> _conversationClientAIRepository;
    private readonly Lazy<IClientDocumentRepository> _clientDocumentRepository;
    private readonly Lazy<IConversationClientAIMessageRepository> _conversationClientAIMessageRepository;
    #endregion

    private readonly Lazy<ISubscriptionRepository> _subscriptionRepository;
    private readonly Lazy<IUsageRepository> _usageRepository;
    private readonly Lazy<IUserFileRepository> _userFileRepository;


    private readonly Lazy<IInvoiceRepository> _invoiceRepository;



    public RepositoryManager(AppDbContext context, QdrantClient client)
    {
        _dbContext = context;

        _refreshTokenRepository = new(() => new RefreshTokenRepository(_dbContext));
        _caseRepository = new(() => new CaseRepository(_dbContext));
        _clientRepository = new(() => new ClientRepository(_dbContext));
        _caseAssignmentRepository = new(() => new CaseAssignmentRepository(_dbContext));
        _casePartyRepository = new(() => new CasePartyRepository(_dbContext));
        _claimRepository = new(() => new ClaimRepository(_dbContext));
        _notificationRepository = new(() => new NotificationRepository(_dbContext));
        _courtRepository = new(() => new CourtRepository(_dbContext));
        _sessionRepository = new(() => new SessionRepository(_dbContext));
        _caseActivityRepository = new(() => new CaseActivityRepository(_dbContext));

        _clientMessageRepository = new(() => new ClientMessageRepository(_dbContext));
        _messageAttachmentRepository = new(() => new MessageAttachmentRepository(_dbContext));

        _conversationLawyerAIMessageRepository =
            new(() => new ConversationLawyerAIMessageRepository(_dbContext));

        _conversationLawyerAIRepository =
            new(() => new ConversationLawyerAIRepository(_dbContext));

        _documentRepository = new(() => new DocumentRepository(_dbContext));
        _documentCategoryRepository = new(() => new DocumentCategoryRepository(_dbContext));

        _lawyerRepository = new(() => new LawyerRepository(_dbContext));

        _consultationRepository = new(() => new ConsultationRepository(_dbContext));

        _consultationFeeRepository = new(() => new ConsultationFeeRepository(_dbContext));


        _specializationRepository = new(() => new SpecializationRepository(_dbContext));
        _reviewRepository = new(() => new ReviewRepository(_dbContext));

        _userRepository = new(() => new UserRepository(_dbContext));

        _subscriptionRepository =
    new(() => new SubscriptionRepository(_dbContext));

        _usageRepository =
            new(() => new UsageRepository(_dbContext));

        _userFileRepository =
            new(() => new UserFileRepository(_dbContext));


        _invoiceRepository =
    new(() => new InvoiceRepository(_dbContext));

        // Chat Client AI
        _conversationClientAIRepository = new Lazy<IConversationClientAIRepository>(
            () => new ConversationClientAIRepository(context));

        _clientDocumentRepository = new Lazy<IClientDocumentRepository>(
            () => new ClientDocumentRepository(context));
        _conversationClientAIMessageRepository = new Lazy<IConversationClientAIMessageRepository>(
            () => new ConversationClientAIMessageRepository(context));

    }
    // Chat Client AI
    public IConversationClientAIRepository ConversationClientAI => _conversationClientAIRepository.Value;
    public IClientDocumentRepository ClientDocument => _clientDocumentRepository.Value;
    public IConversationClientAIMessageRepository ConversationClientAIMessageRepository => _conversationClientAIMessageRepository.Value;

    // --------- 
    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;
    public ICaseRepository CaseRepository => _caseRepository.Value;
    public IClientRepository ClientRepository => _clientRepository.Value;
    public ICaseAssignmentRepository CaseAssignmentRepository => _caseAssignmentRepository.Value;
    public ICasePartyRepository CasePartyRepository => _casePartyRepository.Value;
    public IClaimRepository ClaimRepository => _claimRepository.Value;
    public INotificationRepository NotificationRepository => _notificationRepository.Value;
    public ICourtRepository CourtRepository => _courtRepository.Value;
    public ISessionRepository SessionRepository => _sessionRepository.Value;
    public ICaseActivityRepository CaseActivityRepository => _caseActivityRepository.Value;
    public ILawyerRepository LawyerRepository => _lawyerRepository.Value;
    public IDocumentRepository DocumentRepository => _documentRepository.Value;
    public IDocumentCategoryRepository DocumentCategoryRepository => _documentCategoryRepository.Value;
    public IClientMessageRepository ClientMessageRepository => _clientMessageRepository.Value;
    public IMessageAttachmentRepository MessageAttachmentRepository => _messageAttachmentRepository.Value;

    public IConversationLawyerAIRepository ConversationLawyerAIRepository =>
        _conversationLawyerAIRepository.Value;

    public IConversationLawyerAIMessageRepository ConversationLawyerAIMessageRepository =>
        _conversationLawyerAIMessageRepository.Value;
    public IConsultationRepository ConsultationRepository
        => _consultationRepository.Value;
    public IConsultationFeeRepository ConsultationFeeRepository
        => _consultationFeeRepository.Value;
    ILawyerRepository IRepositoryManager.LawyerRepository => _lawyerRepository.Value;

    public ISpecializationRepository SpecializationRepository => _specializationRepository.Value;

    public ISubscriptionRepository SubscriptionRepository
    => _subscriptionRepository.Value;

    public IUsageRepository UsageRepository
        => _usageRepository.Value;

    public IUserFileRepository UserFileRepository
        => _userFileRepository.Value;

    public IInvoiceRepository InvoiceRepository =>
    _invoiceRepository.Value;


    public IUserRepository UserRepository => _userRepository.Value;




    public async Task RollBackAsync()
    {
        await _dbContext.Database.RollbackTransactionAsync();
    }


    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return await _dbContext.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        await _dbContext.Database.CommitTransactionAsync();
    }



}

