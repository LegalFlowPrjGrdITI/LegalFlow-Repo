using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers
{
    public class DeleteDocumentPointCommandHandler : ResponseHandler,
    IRequestHandler<DeleteDocumentPointFromQdrantCommand, Response<string>>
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
        public DeleteDocumentPointCommandHandler(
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
        public async Task<Response<string>> Handle(DeleteDocumentPointFromQdrantCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var document = await _repositoryManager.DocumentRepository.GetByIdAsync(request.Id);

                if (document is null)
                    return BadRequest<string>("الملف غير موجود");

                // delete from qdrant
                await _aiManager.QdrantIndexer.DeleteDocumentAsync(document.Id);

                // save from database
                await _repositoryManager.DocumentRepository.DeleteAsync(document);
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
}
