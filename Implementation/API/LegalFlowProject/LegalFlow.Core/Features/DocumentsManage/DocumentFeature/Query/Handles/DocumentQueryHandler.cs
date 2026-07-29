
using LegalFlow.Core.Features.Documents.Queries.Models;
using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
namespace LegalFlow.Core.Features.Documents.Queries.Handlers;

public class DocumentQueryHandler : ResponseHandler,
    IRequestHandler<GetDocumentsByCaseIdQuery, Response<List<DocumentResponse>>>,
    IRequestHandler<GetDocumentByLaywerIdQuery, Response<List<DocumentLawyerResponse>>>,
    IRequestHandler<GetDocumentJsonByIdQuery, Response<GenerateDocumentRequest>>,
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

            var lawyerDocuments = await _repositoryManager
                .DocumentRepository
                .GetByConditionAsync(l => l.CreatedByUserId.Equals(lawyerId));

            if (lawyerDocuments is null)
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

    public async Task<Response<GenerateDocumentRequest>> Handle(GetDocumentJsonByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _repositoryManager.DocumentRepository
                .GetByIdAsync(request.Id);
            if (document is null)
                return NotFound<GenerateDocumentRequest>("لا يوجد هذا المستند");

            if (document.DocumentJson is null)
                return BadRequest<GenerateDocumentRequest>("خطأ في الحصول علي الملف");

            var documentJson = JsonSerializer.Deserialize<GenerateDocumentRequest>(document.DocumentJson);
            if (documentJson is null)
                return BadRequest<GenerateDocumentRequest>("خطأ في الحصول علي الملف");

            return Success(documentJson, "تم ارجاح الملف بنجاح");

        }
        catch (Exception)
        {
            return BadRequest<GenerateDocumentRequest>("خطأ في الحصول علي الملف");

        }
    }
}