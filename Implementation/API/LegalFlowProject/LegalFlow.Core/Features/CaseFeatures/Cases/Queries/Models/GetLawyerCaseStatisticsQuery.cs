using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models
{
    public class GetLawyerCaseStatisticsQuery : IRequest<Response<List<GetStatisticByCaseOrAllResponse>>>
    {
    }
}
