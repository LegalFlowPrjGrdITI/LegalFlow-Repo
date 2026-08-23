using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;


public class UploadDocumentCommandHandler :
    ResponseHandler,
     IRequestHandler<UploadDocumentCommand, UploadDocumentResponse>

{
    #region Fileds
    private readonly IWebHostEnvironment _environment;
    private readonly IRepositoryManager _repository;
    private readonly IMediator _medaitor;
    //private readonly ICurrentUserService _currentUser;

    #endregion

    #region Constructors
    public UploadDocumentCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer, IWebHostEnvironment environment, IRepositoryManager repository, IMediator medaitor) : base(stringLocalizer)
    {
        _environment = environment;
        _repository = repository;
        _medaitor = medaitor;
    }

    #endregion

    #region Handle Functions
    public async Task<UploadDocumentResponse> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repository.BeginTransactionAsync();
        try
        {
            var userId = await _medaitor.Send(new GetUserIdQuery());
            string uploadPath = $"Uploads/{userId}";

            await using var stream = request.File.OpenReadStream();

            var storedFile = await _medaitor.Send(new SaveFileCommand(
                stream,
                request.File.FileName,
                request.File.ContentType,
                uploadPath));

            var document = new Document(
                fileName: storedFile.FileName,
                filePath: storedFile.FilePath,
                contentType: storedFile.ContentType,
                fileSize: storedFile.FileSize,
                createdByUserId: userId.Data,
                caseId: request.CaseId,
                sessionId: request.SessionId,
                consultationId: request.ConsultationId,
                documentCategoryId: request.DocumentCategoryId);

            await _repository.DocumentRepository.AddAsync(document);
            await _repository.UserFileRepository.AddAsync(new UserFile
            {
                Id = Guid.NewGuid(),
                UserId = userId.Data,
                DocumentId = document.Id,
                FileName = storedFile.FileName,
                FileSizeBytes = storedFile.FileSize,
                UploadedAt = DateTime.UtcNow
            });

            await _repository.SaveChangesAsync();
            await trans.CommitAsync();

            // فهرسة المستند في محرك البحث الذكي
            BackgroundJob.Enqueue<IMediator>(m =>
                m.Send(new IndexDocumentCommand(document.Id, userId.Data), CancellationToken.None));

            return new UploadDocumentResponse
            {
                DocumentId = document.Id,
                FileName = document.FileName,
                Status = document.Status
            };
        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            throw;
        }
    }
    #endregion
}


