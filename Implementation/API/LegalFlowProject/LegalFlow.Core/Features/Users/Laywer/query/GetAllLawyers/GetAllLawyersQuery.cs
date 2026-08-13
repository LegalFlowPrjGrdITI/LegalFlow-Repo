public sealed record GetAllLawyersQuery
    : IRequest<List<LawyerSearchDto>>;