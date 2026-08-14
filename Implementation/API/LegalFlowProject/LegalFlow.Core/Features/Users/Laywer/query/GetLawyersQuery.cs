public sealed record GetLawyersQuery(
    string? Search = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PaginatedResult<LawyerSearchDto>>;