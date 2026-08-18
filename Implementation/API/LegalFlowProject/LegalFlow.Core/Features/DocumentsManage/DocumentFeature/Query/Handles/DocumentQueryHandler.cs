
using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Core.Features.Documents.Queries.Models;
using LegalFlow.Core.Features.Documents.Queries.Results;
namespace LegalFlow.Core.Features.Documents.Queries.Handlers;

public class DocumentQueryHandler : ResponseHandler,
    IRequestHandler<GetDocumentsByCaseIdQuery, Response<List<DocumentResponse>>>,
    IRequestHandler<GetDocumentByLaywerIdQuery, Response<List<DocumentLawyerResponse>>>,
    IRequestHandler<GetLawyerDocumentsQuery, Response<List<DocumentLawyerResponse>>>,
    IRequestHandler<GetLawyerCaseDocumentListQuery, Response<PagedResult<CaseDocumentResponse>>>,
    IRequestHandler<GetDocumentJsonByIdQuery, Response<DocumentJsonResult>>,
    IRequestHandler<GetDocumentByIdQuery, Response<DocumentResponse>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public DocumentQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IMapper mapper,
        IRepositoryManager repositoryManager,
        IMediator mediator) : base(stringLocalizer)
    {
        _mapper = mapper;
        _repositoryManager = repositoryManager;
        _mediator = mediator;
    }

    public async Task<Response<List<DocumentResponse>>> Handle(GetDocumentsByCaseIdQuery request, CancellationToken cancellationToken)
    {
        var docs = await _repositoryManager.DocumentRepository
            .GetTableNoTracking()
            .Where(d => d.CaseId == request.CaseId)
            .Include(d => d.DocumentCategory)
            .ToListAsync(cancellationToken);

        return Success(_mapper.Map<List<DocumentResponse>>(docs));
    }

    public async Task<Response<DocumentResponse>> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
    {
        var doc = await _repositoryManager.DocumentRepository
            .GetTableNoTracking()
            .Include(d => d.DocumentCategory)
            .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (doc == null) return NotFound<DocumentResponse>();

        return Success(_mapper.Map<DocumentResponse>(doc));
    }

    public async Task<Response<List<DocumentLawyerResponse>>> Handle(GetDocumentByLaywerIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var lawyerId = (await _mediator.Send(new GetUserIdQuery())).Data;


            //var lawyerDocsuments = await _repositoryManager
            //    .DocumentRepository
            //    .GetByConditionAsync(l => l.CreatedByUserId.Equals(lawyerId));

            //var lawyerDocuments = await _repositoryManager
            //    .DocumentRepository
            //    .GetByConditionAsync(l => l.CreatedByUserId.Equals(lawyerId) &&
            //                      l.DocumentCategoryId.Equals(request.CategroyId));

            //if (lawyerDocuments is null)
            //    return NotFound<List<DocumentLawyerResponse>>("لا يوجد ملفات خاصة بك");

            //var result = lawyerDocuments.Select(d => new DocumentLawyerResponse
            //{
            //    FileName = d.FileName,
            //    Id = d.Id,
            //}).ToList();
            var lawyerDocuments = await _repositoryManager
            .DocumentRepository
            .GetByConditionAsync(l => l.CreatedByUserId.Equals(lawyerId) &&
                              l.ConsultationId == null);

            if (lawyerDocuments is null || !lawyerDocuments.Any())
                return NotFound<List<DocumentLawyerResponse>>("لا يوجد ملفات خاصة بك");

            var result = lawyerDocuments.Select(d => new DocumentLawyerResponse
            {
                FileName = d.FileName,
                Id = d.Id,
            }).ToList();


            return Success(result, "تم ارجاح جميع ملفاتك");
        }
        catch (Exception)
        {

            return BadRequest<List<DocumentLawyerResponse>>("فشل في الحصول علي ملفات");
        }
    }

    public async Task<Response<List<DocumentLawyerResponse>>> Handle(GetLawyerDocumentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var lawyerDocuments = await _repositoryManager
                .DocumentRepository
                .GetTableNoTracking()
                .Where(l => l.CreatedByUserId.Equals(request.LawyerId))
                .Include(d => d.DocumentCategory)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync(cancellationToken);

            var result = lawyerDocuments.Select(d => new DocumentLawyerResponse
            {
                Id = d.Id,
                FileName = d.FileName,
                FilePath = d.FilePath,
                ContentType = d.ContentType,
                FileSize = d.FileSize,
                DocumentCategoryName = d.DocumentCategory?.Name,
                CreatedAt = d.CreatedAt
            }).ToList();

            return Success(result, result.Count == 0 ? "لا توجد ملفات لهذا المحامي" : "تم جلب جميع الملفات بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<List<DocumentLawyerResponse>>("فشل في الحصول على ملفات المحامي");
        }
    }
    public async Task<Response<PagedResult<CaseDocumentResponse>>> Handle(
       GetLawyerCaseDocumentListQuery request,
       CancellationToken cancellationToken)
    {
        try
        {
            var lawyerId = (await _mediator.Send(new GetUserIdQuery())).Data;

            // 1. Base Query
            var query = _repositoryManager
                .DocumentRepository
                .GetTableNoTracking()
                .Where(l => l.CreatedByUserId.Equals(lawyerId));


            // 3. File Types Filter (e.g., PDF, Word, images)
            if (request.SelectedTypes != null && request.SelectedTypes.Any())
            {
                // تحويل القائمة للكتائب الصغيرة لتجنب مشاكل حالة الأحرف
                var selectedTypes = request.SelectedTypes.Select(t => t.ToLower()).ToList();

                query = query.Where(d =>
                    (selectedTypes.Contains("pdf") && d.ContentType.ToLower().Contains("pdf")) ||
                    (selectedTypes.Contains("word") && (
                        d.ContentType.ToLower().Contains("word") ||
                        d.ContentType.ToLower().Contains("officedocument") ||
                        d.ContentType.ToLower().Contains("msword")
                    )) ||
                    (selectedTypes.Contains("صور") && d.ContentType.ToLower().StartsWith("image/"))
                );
            }
            // 4. Date Filter
            if (!string.IsNullOrWhiteSpace(request.SelectedDate) &&
                DateTime.TryParse(request.SelectedDate, out var parsedDate))
            {
                query = query.Where(d => d.CreatedAt.Date == parsedDate.Date);
            }

            // 5. Category Filter
            if (!string.IsNullOrWhiteSpace(request.CategoryName) && request.CategoryName != "جميع الأنواع")
            {
                query = query.Where(d => d.DocumentCategory != null && d.DocumentCategory.Name == request.CategoryName);
            }

            // 6. Sorting
            query = request.SortOrder.ToLower() == "oldest"
                ? query.OrderBy(d => d.CreatedAt)
                : query.OrderByDescending(d => d.CreatedAt);

            // 7. Get Total Count for Pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // 8. Fetch Paginated Records
            var items = await query
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(d => new CaseDocumentResponse
                {
                    Id = d.Id,
                    FileName = d.FileName,
                    Extention = d.ContentType,
                    FilePath = d.FilePath,
                    CaseName = d.Case != null ? d.Case.Title : "",
                    FileSize = d.FileSize,
                    DocumentCategoryName = d.DocumentCategory != null ? d.DocumentCategory.Name : null,
                    CreatedAt = d.CreatedAt
                })
                .ToListAsync(cancellationToken);

            // 9. Build Paged Result
            var pagedResult = new PagedResult<CaseDocumentResponse>
            {
                Items = items,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return Success(pagedResult, totalCount == 0 ? "لا توجد ملفات لهذا المحامي" : "تم جلب جميع الملفات بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<PagedResult<CaseDocumentResponse>>("فشل في الحصول على ملفات المحامي");
        }
    }

    //public async Task<Response<DocumentJsonResult>> Handle(GetDocumentJsonByIdQuery request, CancellationToken cancellationToken)
    //{
    //    try
    //    {
    //        var document = await _repositoryManager.DocumentRepository.GetByIdAsync(request.Id);

    //        if (document is null)
    //            return NotFound<DocumentJsonResult>("لا يوجد هذا المستند");
    //        DocumentJsonResult doc = null;
    //        if (string.IsNullOrEmpty(document.DocumentJson))
    //        {
    //            doc = (await _mediator.Send(new GetDocumentLawyerJsonQuery(document))).Data;

    //            // convert object to json to save json text in database
    //            var documentObject = new
    //            {
    //                Title = doc.DocumentTitle,
    //                Sections = doc.Sections.Select(section => new
    //                {
    //                    Title = section.Title,
    //                    Fields = section.Fields.Select(field => new
    //                    {
    //                        Label = field.Label,
    //                        Values = field.Values
    //                    })
    //                })
    //            };

    //            document.DocumentJson = JsonSerializer.Serialize(
    //                documentObject,
    //                new JsonSerializerOptions
    //                {
    //                    WriteIndented = true,
    //                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping

    //                });
    //            await _repositoryManager.SaveChangesAsync();
    //        }

    //        var documentJson = doc;
    //        if (documentJson is null)
    //            return BadRequest<DocumentJsonResult>("خطأ في الحصول علي الملف");

    //        return Success(documentJson, "تم ارجاح الملف بنجاح");

    //    }
    //    catch (Exception)
    //    {
    //        return BadRequest<DocumentJsonResult>("خطأ في الحصول علي الملف");

    //    }
    //}

    public async Task<Response<DocumentJsonResult>> Handle(GetDocumentJsonByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _repositoryManager.DocumentRepository.GetByIdAsync(request.Id);

            if (document is null)
                return NotFound<DocumentJsonResult>("لا يوجد هذا المستند");

            DocumentJsonResult doc;

            if (string.IsNullOrEmpty(document.DocumentJson))
            {
                doc = (await _mediator.Send(new GetDocumentLawyerJsonQuery(document))).Data;

                if (doc is null)
                    return BadRequest<DocumentJsonResult>("خطأ في الحصول علي الملف");

                document.DocumentJson = JsonSerializer.Serialize(
                    doc,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    });

                await _repositoryManager.SaveChangesAsync();
            }
            else
            {
                doc = JsonSerializer.Deserialize<DocumentJsonResult>(
                    document.DocumentJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (doc is null)
                    return BadRequest<DocumentJsonResult>("خطأ في الحصول علي الملف");
            }

            return Success(doc, "تم ارجاع الملف بنجاح");
        }
        catch (Exception)
        {
            return BadRequest<DocumentJsonResult>("خطأ في الحصول علي الملف");
        }
    }
}