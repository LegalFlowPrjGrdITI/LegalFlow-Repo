
namespace LegalFlow.Core.Features.Documents.Commands.Handlers
{
    public class DocumentCommandHandler : ResponseHandler,
        IRequestHandler<AddDocumentCommand, Response<DocumentResponse>>,
        IRequestHandler<EditDocumentCommand, Response<string>>,
        IRequestHandler<DeleteDocumentCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;

        public DocumentCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment env) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
        }

        public async Task<Response<DocumentResponse>> Handle(AddDocumentCommand request, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized<DocumentResponse>();

            var document = new Document
            {
                CaseId = request.CaseId,
                FileName = request.FileName,
                FilePath = request.FilePath,
                FileType = request.FileType,
                Size = request.Size,
                DocumentCategoryId = request.DocumentCategoryId,
                IsConfidential = request.IsConfidential,
                UploadedByUserId = userId.Value
            };

            await _repositoryManager.DocumentRepository.AddAsync(document);
            await _repositoryManager.DocumentRepository.SaveChangesAsync();

            return Created(_mapper.Map<DocumentResponse>(document));
        }

        public async Task<Response<string>> Handle(EditDocumentCommand request, CancellationToken cancellationToken)
        {
            var doc = await _repositoryManager.DocumentRepository
                .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (doc == null) return NotFound<string>();

            doc.DocumentCategoryId = request.DocumentCategoryId;
            doc.IsConfidential = request.IsConfidential;

            await _repositoryManager.DocumentRepository.UpdateAsync(doc);
            await _repositoryManager.DocumentRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }

        public async Task<Response<string>> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var doc = await _repositoryManager.DocumentRepository
                .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (doc == null) return NotFound<string>();

            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", doc.FilePath.TrimStart('/'));
            if (File.Exists(fullPath)) File.Delete(fullPath);

            await _repositoryManager.DocumentRepository.DeleteAsync(doc);
            await _repositoryManager.DocumentRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Deleted]);
        }

        private Guid? GetCurrentUserId()
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == nameof(UserClaimModel.Id))?.Value;
            return Guid.TryParse(idClaim, out var id) ? id : null;
        }
    }
}