using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.AI.Constants;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

public class DocumentCaseCommandHandler : ResponseHandler,
    IRequestHandler<AddCaseDocumentCommand, Response<Documents.Queries.Results.DocumentResponse>>,
    IRequestHandler<EditDocumentCommand, Response<string>>,
    IRequestHandler<DeleteDocumentCommand, Response<string>>,
    IRequestHandler<DeleteCaseDocumentCommand, Response<bool>>
{
    #region Fields
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;
    private readonly IAIManager _aIManager;
    #endregion

    #region Constructors
    public DocumentCaseCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor,
        IMapper mapper,
        IWebHostEnvironment env,
        IAIManager aIManager,
        IMediator mediator,
        AppDbContext context) : base(stringLocalizer)
    {
        _sharedResources = stringLocalizer;
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
        _mapper = mapper;
        _env = env;
        _aIManager = aIManager;
        _mediator = mediator;
        _context = context;
    }
    #endregion

    #region Handle Functions
    public async Task<Response<DocumentResponse>> Handle(AddCaseDocumentCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repositoryManager.BeginTransactionAsync();
        try
        {

            var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
            if (userId == null) return Unauthorized<Documents.Queries.Results.DocumentResponse>();

            var document = new Document(
                fileName: request.FileName,
                filePath: request.FilePath,
                contentType: request.FileType,
                fileSize: request.Size,
                createdByUserId: userId.Value,
                caseId: request.CaseId,
                documentCategoryId: request.DocumentCategoryId,
                isConfidential: request.IsConfidential
            );
            await _repositoryManager.DocumentRepository.AddAsync(document);
            await _repositoryManager.UserFileRepository.AddAsync(new UserFile
            {
                Id = Guid.NewGuid(),
                DocumentId = document.Id,
                UserId = userId ?? Guid.Empty,
                FileName = request.FileName,
                FileSizeBytes = request.Size,
                UploadedAt = DateTime.UtcNow
            });
            await _repositoryManager.SaveChangesAsync();
            await trans.CommitAsync();

            // فهرسة المستند في محرك البحث الذكي (في الخلفية عشان الرفع ميتأخرش)
            BackgroundJob.Enqueue<IMediator>(m =>
                m.Send(new IndexDocumentCommand(document.Id, userId.Value), CancellationToken.None));

            return Created(_mapper.Map<DocumentResponse>(document));

        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            return BadRequest<DocumentResponse>("حدث خطأ");
        }
    }

    public async Task<Response<string>> Handle(EditDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = await _repositoryManager.DocumentRepository
            .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (doc == null) return NotFound<string>();

        doc.UpdateDocument(request.DocumentCategoryId, request.IsConfidential);

        await _repositoryManager.DocumentRepository.UpdateAsync(doc);
        await _repositoryManager.DocumentRepository.SaveChangesAsync();

        return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
    }

    public async Task<Response<string>> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repositoryManager.BeginTransactionAsync();
        try
        {

            Guid userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;
            var doc = await _repositoryManager.DocumentRepository
                .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (doc == null) return NotFound<string>();

            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", doc.FilePath.TrimStart('/'));
            if (File.Exists(fullPath)) File.Delete(fullPath);

            // شيل نقاط المستند من محرك البحث قبل الحذف
            var indexFilter = new Filter();
            indexFilter.Must.Add(Conditions.MatchKeyword(PayloadKeys.DocumentId, doc.Id.ToString()));

            try
            {
                await _aIManager.QdrantIndexer.DeleteAsync(
                    collectionName: "lawyer-client-documents",
                    filter: indexFilter);
            }
            catch (Exception)
            {
                // فشل تنظيف الفهرس مش سبب لإلغاء الحذف
            }

            await _repositoryManager.DocumentRepository.DeleteAsync(doc);
            await _repositoryManager.UserFileRepository.DeleteByIdAndDocumentIdAsync(doc.Id, userId);
            await _repositoryManager.SaveChangesAsync();
            await trans.CommitAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Deleted]);

        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            return BadRequest<string>("حدث خطأ أثناء محاولة حذف المستند");
        }
    }

    public async Task<Response<bool>> Handle(DeleteCaseDocumentCommand request, CancellationToken cancellationToken)
    {
        var trans = await _repositoryManager.BeginTransactionAsync();



        // 1. جلب معرف المحامي الحالي لضمان حماية البيانات Multi-Tenancy
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        // 2. البحث عن المستند في قاعدة البيانات مع التحقق من ملكية المحامي
        var document = await _context.Documents
            .Include(d => d.Case)
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId && d.CreatedByUserId == userId, cancellationToken);

        if (document == null)
        {
            return NotFound<bool>("المستند غير موجود أو ليس لديك صلاحية لحذفه");
        }

        try
        {
            // 3. حذف الملف الفعلي من السيرفر (File System) إذا كان المسار موجوداً
            if (!string.IsNullOrEmpty(document.FilePath) && File.Exists(document.FilePath))
            {
                File.Delete(document.FilePath);
            }

            // 4. حذف الـ Vector Points الخاصة بالملف من Qdrant
            var filter = new Filter();
            filter.Must.Add(Conditions.MatchKeyword(PayloadKeys.DocumentId, document.Id.ToString()));
            filter.Must.Add(Conditions.MatchKeyword(PayloadKeys.LawyerId, userId.ToString()));

            await _aIManager.QdrantIndexer.DeleteAsync(
                collectionName: "lawyer-client-documents",
                filter: filter
            );

            // 5. حذف سجل المستند من قاعدة البيانات SQL Server
            _context.Documents.Remove(document);

            await _repositoryManager.UserFileRepository.DeleteByIdAndDocumentIdAsync(document.Id, userId);
            await _repositoryManager.SaveChangesAsync();
            await trans.CommitAsync();
            return Success(true, "تم حذف المستند والبيانات المرتبطة به بنجاح");
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();
            return BadRequest<bool>("حدث خطأ أثناء محاولة حذف المستند");
        }
    }


    #endregion
}