using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.query.GetAllLawyers
{
    using MediatR;

    public class GetAllLawyersQuery : IRequest<List<GetAllLawyersResponse>>
    {
        public string? Name { get; set; }

        public Guid? SpecializationId { get; set; }

        public int? MinYearsExperience { get; set; }

        public int? MaxYearsExperience { get; set; }
    }
}
