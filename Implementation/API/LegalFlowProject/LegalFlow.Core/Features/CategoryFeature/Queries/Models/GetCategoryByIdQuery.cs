namespace LegalFlow.Core.Features.CategoryFeature.Queries.Models;

public record GetCategoryByIdQuery(string Id)
    : IRequest<Response<GetCategoryByIdResponse>>;
