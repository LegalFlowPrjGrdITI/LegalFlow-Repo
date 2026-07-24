using Hangfire;
using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Entities.Models.Docs;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

public class DocumentCommandHandler : ResponseHandler,
    IRequestHandler<AddDocumentCommand, Response<string>>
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
    public DocumentCommandHandler(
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
                 uploadedByUserId: currentUserId,
                 caseId: request.CaseId,
                 isConfidential: false,
                 sessionId: request.SessionId,
                 consultationId: request.ConsultationId,
                 documentCategoryId: category.Id
             );

            await _repositoryManager.DocumentRepository.AddAsync(document);
            await _repositoryManager.DocumentRepository.SaveChangesAsync();

            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UploadLawFileCommand(storedFile.FileName, storedFile.FilePath,
                request.FormFile.FileName, QdrantCollections.Admin, request.CategoryId.ToString(), document.Id.ToString()))
            );

            return Success<string>(null, null, "Success Add Document");
        }
        catch (Exception)
        {
            return BadRequest<string>("Failed Add Document");

        }
    }


    #endregion
}
