public sealed class GetAllLawyersHandler
    : IRequestHandler<GetAllLawyersQuery, List<LawyerSearchDto>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetAllLawyersHandler(IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<List<LawyerSearchDto>> Handle(
        GetAllLawyersQuery request,
        CancellationToken cancellationToken)
    {
        var lawyers = await _repositoryManager
            .LawyerRepository
            .GetLawyersForSearchAsync(cancellationToken);
       
        return lawyers.Select(lawyer => new LawyerSearchDto
        {
            Id = lawyer.Id,
            Name = lawyer.Name,
            ImageUrl = lawyer.ImageUrl,
            Government = lawyer.Government,
            ExperienceYears = lawyer.ExperienceYears,
            Rate = lawyer.Rate,
            ReviewsCount = lawyer.Reviews.Count,
            Availability = lawyer.Availability,
            Bio = lawyer.Bio,
            Status=lawyer.Status,
            Specializations = lawyer.lawyerSpecializations
                .Select(x => x.Specialization.Name)
                .ToList()

        }).ToList();
    }
}