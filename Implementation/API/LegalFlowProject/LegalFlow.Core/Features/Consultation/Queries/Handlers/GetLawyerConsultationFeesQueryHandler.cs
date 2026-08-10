
using LegalFlow.Core.Features.Consultations.Queries.Models;

namespace LegalFlow.Core.Features.Consultations.Queries.Handlers;

public class GetLawyerConsultationFeesQueryHandler : ResponseHandler, IRequestHandler<GetLawyerConsultationFeesQuery, Response<List<ConsultationFeeResponse>>>
{
    private readonly IRepositoryManager _repositoryManager;

    public GetLawyerConsultationFeesQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
    }

    public async Task<Response<List<ConsultationFeeResponse>>> Handle(GetLawyerConsultationFeesQuery request, CancellationToken cancellationToken)
    {
        var fees = await _repositoryManager.ConsultationFeeRepository
            .GetTableNoTracking()
            .Where(f => f.LawyerId == request.LawyerId)
            .Select(f => new ConsultationFeeResponse
            {
                Type = f.Type,
                Price = f.Price,
                DurationMinutes = f.DurationMinutes
            })
            .ToListAsync(cancellationToken);

        return Success(fees);
    }
}