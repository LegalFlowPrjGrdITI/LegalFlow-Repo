using LegalFlow.Core.Features.Authorization.Quaries.Results;

namespace LegalFlow.Core.Features.Authorization.Quaries.Models
{
    public class GetRolesListQuery : IRequest<Response<List<GetRolesListResult>>>
    {
    }
}
