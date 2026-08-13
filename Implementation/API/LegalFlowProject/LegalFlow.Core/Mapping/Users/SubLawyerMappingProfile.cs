using LegalFlow.Core.Features.Users.SubLawyers.Queries.Results;

namespace LegalFlow.Core.Mapping.Users;

public class SubLawyerMappingProfile : Profile
{
    public SubLawyerMappingProfile()
    {
        CreateMap<Lawyer, SubLawyerResponse>();
    }
}
