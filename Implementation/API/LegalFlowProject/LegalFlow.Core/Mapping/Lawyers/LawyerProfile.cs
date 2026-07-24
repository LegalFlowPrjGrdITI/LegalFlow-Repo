using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerSummaries;
using LegalFlow.Core.Features.Users.Lawyers.SharedDto;
using LegalFlow.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Mapping.Lawyers
{
    public class LawyerProfile:Profile
    {

       public LawyerProfile() {

            CreateMap<Specialization,SpecializationDto>();

            CreateMap<Lawyer, LawyerSummary>();

            CreateMap<Lawyer, LawyerDetails>();

            CreateMap<Lawyer,LawyersList>();

        }

    }
}
