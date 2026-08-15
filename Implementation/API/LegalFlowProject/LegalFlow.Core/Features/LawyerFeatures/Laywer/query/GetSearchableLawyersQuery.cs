public sealed record GetSearchableLawyersQuery(
    string? Search = null,
    string? Government = null,
    Guid? SpecializationId = null,
    int? MinExperience = null,
    int? MaxExperience = null,
    decimal? MinRate = null,
    decimal? MaxRate = null,
    bool? Availability = null,
    LawyerSortBy? SortBy =LawyerSortBy.Name,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PaginatedResult<LawyerSearchDto>>;