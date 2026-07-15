using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Mapping.Cases
{
    public class CaseMappingProfile : Profile
    {
        public CaseMappingProfile()
        {
            CreateMap<Case, CaseResponse>();
        }
    }
}
