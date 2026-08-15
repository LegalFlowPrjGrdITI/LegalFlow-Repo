public sealed class GetLawyersHandler
    : IRequestHandler<GetLawyersQuery, PaginatedResult<LawyerSearchDto>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetLawyersHandler(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<PaginatedResult<LawyerSearchDto>> Handle(
        GetLawyersQuery request,
        CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber < 1
            ? 1
            : request.PageNumber;

        var pageSize = request.PageSize is < 1 or > 100000000
            ? 10
            : request.PageSize;

        var result = await _repositoryManager
            .LawyerRepository
            .GetLawyersForSearchAsync(
                request.Search,
                pageNumber,
                pageSize,
                cancellationToken);

        var data = result.Lawyers
            .Select(lawyer => new LawyerSearchDto
            {
                Id = lawyer.Id,
                Name = lawyer.Name,
                Status=lawyer.Status,
                ImageUrl = lawyer.ImageUrl,
                Government = lawyer.Government,
                ExperienceYears = lawyer.ExperienceYears,
                Rate = lawyer.Rate,
                ReviewsCount = lawyer.Reviews.Count,
                Availability = lawyer.Availability,
                Bio = lawyer.Bio,

                Specializations = lawyer.lawyerSpecializations
                    .Select(x => x.Specialization.Name)
                    .ToList()
            })
            .ToList();

        return PaginatedResult<LawyerSearchDto>.Success(
            data,
            result.TotalCount,
            pageNumber,
            pageSize);
    }
}