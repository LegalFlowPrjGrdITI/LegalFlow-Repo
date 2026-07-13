using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers.Models;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers;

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

            //var role = _httpContextAccessor.HttpContext?.User?
            //       .Claims
            //       .FirstOrDefault(c => c.Type == nameof(UserClaimModel.Role))
            //       ?.Value;

            var role = "Admin";

            if (role is null || currentUserId is null)
                return BadRequest<string>("User is not authenticated.");

            var category = await _repositoryManager.DocumentCategoryRepository
                .GetByIdAsync(request.CategoryId);
            if (category is null)
                return BadRequest<string>("Invalid Category Document");


            var storedFile = await _aiManager.FileStorage.SaveAsync(
               request.FormFile.OpenReadStream(),
               request.FormFile.FileName,
               request.FormFile.ContentType,
               currentUserId,
               role,
               category.StorageFolder);

            var document = new Document(
                 fileName: storedFile.FileName,
                 filePath: storedFile.FilePath,
                 contentType: storedFile.ContentType,
                 fileSize: storedFile.FileSize,
                 uploadedByUserId: Guid.Parse(currentUserId),
                 //caseId: request.CaseId,
                 //sessionId: request.SessionId,
                 //consultationId: request.ConsultationId,
                 documentCategoryId: category.Id
             );

            await _repositoryManager.DocumentRepository.AddAsync(document);
            await _repositoryManager.DocumentRepository.SaveChangesAsync();

            return Success<string>(null, null, "Success Add Document");
        }
        catch (Exception)
        {
            return BadRequest<string>("Failed Add Document");

        }
    }


    #endregion
}
