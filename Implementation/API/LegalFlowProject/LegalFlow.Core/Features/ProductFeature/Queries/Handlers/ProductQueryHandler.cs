
namespace LegalFlow.Core.Features.ProductFeature.Queries.Handlers;

public class ProductQueryHandler :
    ResponseHandler,
    IRequestHandler<GetProductListQuery, Response<List<GetProductListResponse>>>,
    IRequestHandler<GetProductByIdQuery, Response<GetProductByIdResponse>>,
    IRequestHandler<GetProductPaginatedListQuery, PaginatedResult<GetProductPaginatedListResponse>>

{

    #region Fields
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _stringLocalizer;
    #endregion

    #region CTOR
    public ProductQueryHandler(IStringLocalizer<SharedResources> stringLocalizer, IMapper mapper, IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _stringLocalizer = stringLocalizer;
        _mapper = mapper;
        _repositoryManager = repositoryManager;
    }
    #endregion

    #region Function Handlers
    public async Task<Response<List<GetProductListResponse>>> Handle(GetProductListQuery request, CancellationToken cancellationToken)
    {
        var products = await _repositoryManager.ProductRepository.GetTableNoTracking().ToListAsync();

        var productsDto = _mapper.Map<List<GetProductListResponse>>(products);

        var result = Success(productsDto, "Get All Data Successfully");

        result.Meta = new
        {
            Count = productsDto.Count(),
        };

        return result;
    }

    public async Task<Response<GetProductByIdResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product =
           await _repositoryManager.ProductRepository.GetTableNoTracking()
           .Include(p => p.Category)
           .Where(p => p.Id.Equals(request.Id))
           .FirstOrDefaultAsync();

        if (product == null) return NotFound<GetProductByIdResponse>("Object not Found");

        var productDto = _mapper.Map<GetProductByIdResponse>(product);

        return Success(productDto, "Get Data Successfully");
    }

    public async Task<PaginatedResult<GetProductPaginatedListResponse>> Handle(GetProductPaginatedListQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Product>? FilterQuery = FilterPaginatedQuerable(request.OrderBy, request.Search, request.CategoryId);

        var products = await FilterQuery
           .ToPaginatedListAsync(request.PageNumber, request.PageSize);

        var PaginatedList = _mapper.Map<List<GetProductPaginatedListResponse>>(products.Data);

        return new PaginatedResult<GetProductPaginatedListResponse>
        {
            Data = PaginatedList,
            Meta = new
            {
                Count = PaginatedList.Count(),
                ItemsCount = await _repositoryManager.ProductRepository.CountAsync()
            },
            Succeeded = true,
        };
    }
    public IQueryable<Product> FilterPaginatedQuerable(ProductEnum orderingEnum, string? search, string? categoryId)
    {
        var querable = _repositoryManager
            .ProductRepository
            .GetTableNoTracking()
            .Include(x => x.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            querable = querable.Where(x => x.NameAr.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
        {
            querable = querable.Where(x => x.CategoryId == categoryId);
        }

        switch (orderingEnum)
        {
            case ProductEnum.ID:
                querable = querable.OrderBy(x => x.Id);
                break;

            case ProductEnum.Name:
                querable = querable.OrderBy(x => x.NameAr);
                break;

            case ProductEnum.Price:
                querable = querable.OrderBy(x => x.Price);
                break;

            case ProductEnum.DepartmentName:
                querable = querable.OrderBy(x => x.Category.NameAr);
                break;
        }

        return querable;
    }
    #endregion
}
