using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Models;

public class GetMySubLawyersQuery : IRequest<Response<PaginatedResult<SubLawyerResponse>>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? Search { get; set; }
    public UserStatus? Status { get; set; }
    public bool? Availability { get; set; }
}
