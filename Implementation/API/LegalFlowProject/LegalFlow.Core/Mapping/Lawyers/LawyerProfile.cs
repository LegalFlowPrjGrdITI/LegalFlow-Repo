using LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerSummaries;
using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Mapping.Lawyers;

public class LawyerProfile : Profile
{

    public LawyerProfile()
    {

        CreateMap<Specialization, SpecializationDto>();

        CreateMap<Lawyer, LawyerSummary>();

        CreateMap<Lawyer, LawyerDetails>();

        CreateMap<Lawyer, LawyersList>();

    }

}
