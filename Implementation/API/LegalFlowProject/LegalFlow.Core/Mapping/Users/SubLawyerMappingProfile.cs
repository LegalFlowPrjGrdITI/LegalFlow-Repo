using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Results;

namespace LegalFlow.Core.Mapping.Users;

public class SubLawyerMappingProfile : Profile
{
    public SubLawyerMappingProfile()
    {
        CreateMap<Lawyer, SubLawyerResponse>();
    }
}
