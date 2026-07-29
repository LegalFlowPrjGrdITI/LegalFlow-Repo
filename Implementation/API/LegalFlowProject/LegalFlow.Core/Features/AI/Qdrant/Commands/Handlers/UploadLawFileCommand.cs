
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileHandler : ResponseHandler,
    IRequestHandler<UploadLawFileCommand, Response<string>>,
    IRequestHandler<UploadLawFileByAdminCommand, Response<string>>
{
    #region Fields
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IAIManager _aIManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMediator _mediator;

    #endregion

    #region CTORs
    public UploadLawFileHandler(
  IEnumerable<ITextExtractor> extractors,
  LawChunker chunker,
  IAIManager aiManager,
  IStringLocalizer<SharedResources> stringLocalizer,
  IMediator mediator,
  IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _aIManager = aiManager;
        _mediator = mediator;
        _repositoryManager = repositoryManager;
    }
    #endregion

    #region Hadlers
    // Unknown
    public async Task<Response<string>> Handle(UploadLawFileCommand request, CancellationToken ct)
    {
        try
        {
            //await _mediator.Send(
            //     new UploadLawFileToQdrantCommand(
            //         request.FileName, request.PathFile,
            //         request.Extention, request.CollectionName,
            //         request.CategoryId,
            //         request.DocumentId));


            // mark document as completed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Completed,
                    ErrorMessage = null
                })
            );
            return Success<string>(null, null, message: "Success Upoload");
        }
        catch (Exception)
        {

            // mark document as Failed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Failed,
                    ErrorMessage = "برجاء اعداة رفع الملف مرة اخري لمعالجته"
                })
            );
            return BadRequest<string>("Fail Upoload");
        }
    }


    // admin upload law file in qdrant 
    public async Task<Response<string>> Handle(UploadLawFileByAdminCommand request, CancellationToken ct)
    {
        var documentId = Guid.NewGuid();
        var trans = await _repositoryManager.BeginTransactionAsync();
        try
        {
            var adminId = (await _mediator.Send(new GetUserIdQuery())).Data;

            //fetch category 
            var category = await _repositoryManager.DocumentCategoryRepository.GetByIdAsync(request.CategoryId);
            if (category is null)
                return BadRequest<string>("هذا التصنيف غير موجود");

            var saveFile = await _mediator.Send(new SaveFileCommand(
                 request.FormFile.OpenReadStream(),
                 request.FormFile.FileName,
                 request.FormFile.ContentType,
                 $"Admin/{category.StorageFolder}"
            ));

            // Save document to database
            var doc = new Document(saveFile.FileName, saveFile.FilePath, request.FormFile.ContentType,
                saveFile.FileSize, adminId, null, null, null, request.CategoryId);

            await _repositoryManager.DocumentRepository.AddAsync(doc);
            await _repositoryManager.SaveChangesAsync();

            // Upload file to qdrant as background job
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UploadLawFileToQdrantCommand(
                            CollectionType.Admin,
                            documentId,
                            request.CategoryId,
                            category.StorageFolder,
                            null,   // LawyerId
                            null,   // CaseId
                            null,   // ConsultationId
                            saveFile.FileName,
                            saveFile.FilePath,
                            saveFile.Extension
                        )));

            await trans.CommitAsync();

            return Success<string>(null, null, message: "تم اضافة الملف بنجاح");
        }
        catch (Exception)
        {
            await trans.RollbackAsync();

            return BadRequest<string>("فشل في اضافة الملف");
        }
    }

    #endregion
}