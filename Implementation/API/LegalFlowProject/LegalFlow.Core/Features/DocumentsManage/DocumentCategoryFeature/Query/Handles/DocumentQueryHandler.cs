
using LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Models;
using LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Results;

namespace LegalFlow.Core.Features.Documents.DocumentCategoryFeature.Queries.Handlers;

public class DocumentQueryHandler : ResponseHandler,
    IRequestHandler<GetDocumentCategoryListQuery, Response<List<DocumentCategoryResponse>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMediator _mediator;

    public DocumentQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
         IRepositoryManager repositoryManager,
        IMediator mediator) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _mediator = mediator;
    }

    public async Task<Response<List<DocumentCategoryResponse>>> Handle(GetDocumentCategoryListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;
            if (currentUserId == Guid.Empty)
                return BadRequest<List<DocumentCategoryResponse>>("هذا المستخدم غير موجود");

            var documentCategories = await _repositoryManager.DocumentCategoryRepository
                .GetByConditionAsync(c => c.CreatedByUserId.Equals(currentUserId) || c.IsAdmin == true);

            if (documentCategories is null)
                return NotFound<List<DocumentCategoryResponse>>("لا توجد فئات");

            var result = documentCategories.Select(c => new DocumentCategoryResponse
            {
                Id = c.Id,
                CreatedByUserId = c.CreatedByUserId ?? Guid.NewGuid(),
                IsByAdmin = c.IsAdmin,
                Name = c.Name,
            }).ToList();

            return Success(result, "تم ارجاح الفئات بنجاح");

        }
        catch (Exception)
        {
            return BadRequest<List<DocumentCategoryResponse>>("فشل في ارجاع الفئات");

            throw;
        }
    }

}