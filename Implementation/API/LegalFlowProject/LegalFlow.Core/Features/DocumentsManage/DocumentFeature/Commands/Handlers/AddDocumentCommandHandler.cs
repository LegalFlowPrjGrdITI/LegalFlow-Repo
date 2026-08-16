using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.AI.Constants;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

public class AddDocumentCommandHandler : ResponseHandler,
    IRequestHandler<AddDocumentCommand, Response<string>>,
    IRequestHandler<AddDocumentByLawyerCommand, Response<string>>
{
    #region Fields
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    private readonly IAIManager _aiManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMediator _mediator;
    private readonly AppDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;


    #endregion

    #region Constructors
    public AddDocumentCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IMediator mediator,
        IRepositoryManager repositoryManager,
        AppDbContext dbContext,
        IAIManager aiManager,
        IHttpContextAccessor httpContextAccessor) : base(stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
        _mediator = mediator;
        _repositoryManager = repositoryManager;
        _dbContext = dbContext;
        _aiManager = aiManager;
        _httpContextAccessor = httpContextAccessor;
    }


    #endregion

    #region Handle Functions

    public async Task<Response<string>> Handle(AddDocumentCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repositoryManager.BeginTransactionAsync();
        try
        {
            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var roleTest = _httpContextAccessor.HttpContext?.User?
                   .Claims
                   .FirstOrDefault(c => c.Type == nameof(UserClaimModel.Role))
                   ?.Value;

            var role = "Admin";


            if (role is null)
                return BadRequest<string>("User is not authenticated.");

            var category = await _repositoryManager.DocumentCategoryRepository
                .GetByIdAsync(request.CategoryId);
            if (category is null)
                return BadRequest<string>("Invalid Category Document");

            var streamFile = request.FormFile.OpenReadStream();

            var storedFile = await _aiManager.FileStorage.SaveAsync(
               streamFile,
               request.FormFile.FileName,
               request.FormFile.ContentType,
               currentUserId.ToString(),
               role,
               category.StorageFolder);

            var document = new Document(
                 fileName: storedFile.FileName,
                 filePath: storedFile.FilePath,
                 contentType: storedFile.ContentType,
                 fileSize: storedFile.FileSize,
                 createdByUserId: currentUserId,
                 caseId: request.CaseId,
                 isConfidential: false,
                 sessionId: request.SessionId,
                 consultationId: request.ConsultationId,
                 documentCategoryId: category.Id
             );

            await _repositoryManager.DocumentRepository.AddAsync(document);
            await _repositoryManager.UserFileRepository.AddAsync(new UserFile
            {
                Id = Guid.NewGuid(),
                DocumentId = document.Id,
                UserId = currentUserId,
                FileName = storedFile.FileName,
                FileSizeBytes = storedFile.FileSize,
                UploadedAt = DateTime.UtcNow
            });
            await _repositoryManager.SaveChangesAsync();
            await trans.CommitAsync();

            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UploadLawFileCommand(storedFile.FileName, storedFile.FilePath,
                request.FormFile.FileName, QdrantCollections.Admin, request.CategoryId.ToString(), document.Id.ToString()))
            );

            return Success<string>(null, null, "Success Add Document");
        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            return BadRequest<string>("Failed Add Document");
        }
    }

    public async Task<Response<string>> Handle(AddDocumentByLawyerCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repositoryManager.BeginTransactionAsync();
        try
        {
            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            List<Document> documents = new List<Document>();
            List<UserFile> userFiles = new List<UserFile>();


            foreach (var file in request.Files)
            {

                var category = await _repositoryManager.DocumentCategoryRepository
                    .GetByIdAsync(file.CategoryId);
                if (category is null)
                    return BadRequest<string>("هذه الفئة غير موجودة");

                var streamFile = file.FormFile.OpenReadStream();

                var storedFile = await _aiManager.FileStorage.SaveAsync(
                   streamFile,
                   file.FileName,
                   file.FormFile.ContentType,
                   currentUserId.ToString(),
                   "Lawyer",
                   category.StorageFolder);
                var docId = Guid.NewGuid();
                documents.Add(new Document(
                    id: docId,
                     fileName: file.FileName,
                     filePath: storedFile.FilePath,
                     contentType: storedFile.ContentType,
                     fileSize: storedFile.FileSize,
                     createdByUserId: currentUserId,
                     caseId: file.CaseId,
                     isConfidential: file.IsConfidential,
                     sessionId: null,
                     consultationId: null,
                     documentCategoryId: category.Id
                 ));

                userFiles.Add(new UserFile
                {
                    Id = Guid.NewGuid(),
                    DocumentId = docId,
                    UserId = currentUserId,
                    FileName = storedFile.FileName,
                    FileSizeBytes = storedFile.FileSize,
                    UploadedAt = DateTime.UtcNow
                });
            }

            await _repositoryManager.DocumentRepository.AddRangeAsync(documents);
            await _repositoryManager.UserFileRepository.AddRangeAsync(userFiles);
            await _repositoryManager.SaveChangesAsync();
            await trans.CommitAsync();

            // 2. Enqueue background jobs for documents that are attached to a case
            foreach (var doc in documents.Where(d => d.CaseId.HasValue))
            {
                BackgroundJob.Enqueue<IMediator>(m =>
                    m.Send(new IndexDocumentCommand(doc.Id, currentUserId), CancellationToken.None));
            }

            return Success<string>(null, null, "تم اضافة الملفات بنجاح");
        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            return BadRequest<string>("فشل في اضافة الملفات");

        }
    }
    #endregion
}
