using LegalFlow.Core.Features.Cases.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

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
