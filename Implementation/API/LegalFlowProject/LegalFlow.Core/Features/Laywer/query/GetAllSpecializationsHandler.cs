public sealed class GetAllSpecializationsHandler
    : IRequestHandler<
        GetAllSpecializationsQuery,
        List<SpecializationDto>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetAllSpecializationsHandler(
        IRepositoryManager repositoryManager)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<List<SpecializationDto>> Handle(
        GetAllSpecializationsQuery request,
        CancellationToken cancellationToken)
    {
        var specializations =
            await _repositoryManager
                .SpecializationRepository
                .GetAllAsync(cancellationToken);

        return specializations
            .Select(x => new SpecializationDto
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToList();
    }
}