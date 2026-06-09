using LegalFlow.Core.Features.Authorization.Quaries.Results;

namespace LegalFlow.Core.Features.Authorization.Quaries.Models
{
    public class GetRoleByIdQuery : IRequest<Response<GetRoleByIdResult>>
    {
        public int Id { get; set; }
    }
}
