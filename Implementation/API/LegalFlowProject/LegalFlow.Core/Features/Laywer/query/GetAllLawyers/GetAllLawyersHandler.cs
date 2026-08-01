using LegalFlow.Infrastructure.IRepository.Lawyers;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.query.GetAllLawyers
{
    using MediatR;

    public class GetAllLawyersHandler : IRequestHandler<GetAllLawyersQuery, List<GetAllLawyersResponse>>
    {

        private readonly IRepositoryManager repositoryManager;

        public GetAllLawyersHandler(IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public async Task<List<GetAllLawyersResponse>> Handle(
            GetAllLawyersQuery request,
            CancellationToken cancellationToken)
        {
            var lawyers = await repositoryManager.LawyerRepository.GetAllAsync(request.Name,
    request.SpecializationId,
    request.MinYearsExperience,
    request.MaxYearsExperience);

            return lawyers.Select(x => new GetAllLawyersResponse
            {
                Id = x.Id,
                FullName = x.Name,
                Bio = x.Bio,
                PhoneNumber = x.PhoneNumber,
                ExperinceYears = x.ExperienceYears,
                Address=x.OfficeName,
                Avilability=x.Availability,
                Rate=x.Rate,
                Specialties=x.Specializations.Select(s => s.Name)
                    .ToList() 

            }).ToList();
        }
    }
}
