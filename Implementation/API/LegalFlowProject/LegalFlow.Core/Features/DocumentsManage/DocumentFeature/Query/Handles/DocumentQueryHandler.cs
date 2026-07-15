
using LegalFlow.Core.Features.Documents.Queries.Models;
using LegalFlow.Core.Features.Documents.Queries.Results;
namespace LegalFlow.Core.Features.Documents.Queries.Handlers
{
    public class DocumentQueryHandler : ResponseHandler,
        IRequestHandler<GetDocumentsByCaseIdQuery, Response<List<DocumentResponse>>>,
        IRequestHandler<GetDocumentByIdQuery, Response<DocumentResponse>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;

        public DocumentQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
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
    }
}