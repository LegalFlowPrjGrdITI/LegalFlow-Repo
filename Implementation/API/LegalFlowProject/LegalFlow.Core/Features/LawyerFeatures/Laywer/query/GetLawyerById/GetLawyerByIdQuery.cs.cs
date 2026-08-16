using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Laywer.query.GetLawyerById
{
    public class GetLawyerByIdQuery : IRequest<GetLawyerByIdResponse>
    {
        public Guid Id { get; set; }

        public GetLawyerByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
