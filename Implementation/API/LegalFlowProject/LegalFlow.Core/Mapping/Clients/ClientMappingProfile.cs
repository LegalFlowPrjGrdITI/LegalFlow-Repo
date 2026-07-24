using LegalFlow.Core.Features.Users.Clients.Queries.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Mapping.Clients
{
    public class ClientMappingProfile : Profile
    {
        public ClientMappingProfile()
        {
            CreateMap<Client, ClientResponse>()
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.PhoneNumber));
           }
    }
}
