namespace LegalFlow.Core.Mapping.Products;

public static partial class ProductMapping
{
    public static GetProductByIdResponse MapFromProductToGetProductByIdResponse(this Product product)
    {
        return new GetProductByIdResponse
        {
            Id = product.Id,
            Name = product.Localize(product.NameAr, product.NameEn),
            Price = product.Price,
            CategoryName = product.Category.Localize(product.Category.NameAr, product.Category.NameEn),
            ImagePath = product.ImagePath,
        };
    }
    public static GetProductListResponse MapFromProductToGetProductListResponse(this Product product)
    {
        return new GetProductListResponse
        {
            Id = product.Id,
            Name = product.Localize(product.NameAr, product.NameEn),
            Price = product.Price,
            CategoryName = product.Category.Localize(product.Category.NameAr, product.Category.NameEn),
            ImagePath = product.ImagePath,
        };
    }


}

public class ProductProfile : Profile
{
    public ProductProfile()
    {

        CreateMap<Product, GetProductListResponse>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Localize(src.NameAr, src.NameEn)))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Localize(src.Category.NameAr, src.Category.NameEn)));


        CreateMap<Product, GetProductPaginatedListResponse>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Localize(src.NameAr, src.NameEn)))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Localize(src.Category.NameAr, src.Category.NameEn)));

        CreateMap<AddProductCommand, Product>();
        CreateMap<EditProductCommand, Product>();
    }

}
