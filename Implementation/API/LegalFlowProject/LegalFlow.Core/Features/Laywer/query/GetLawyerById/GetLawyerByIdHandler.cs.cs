using LegalFlow.Infrastructure.Repository.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.query.GetLawyerById
{
    internal class GetLawyerByIdHandler : IRequestHandler<GetLawyerByIdQuery, GetLawyerByIdResponse>
    {
        private readonly IRepositoryManager repositoryManager;

        public GetLawyerByIdHandler(IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        
        public async Task<GetLawyerByIdResponse> Handle(
            GetLawyerByIdQuery request,
            CancellationToken cancellationToken)
        {
            var lawyer = await repositoryManager.LawyerRepository.GetByIdAsync(request.Id);

            if (lawyer == null)
                throw new KeyNotFoundException("Lawyer not found.");

            return new GetLawyerByIdResponse
            {
                Id = lawyer.Id,
                Name = lawyer.Name,
                Email = lawyer.Email,
                PhoneNumber = lawyer.PhoneNumber,
                OfficeName = lawyer.OfficeName,
                BarNumber = lawyer.BarNumber,
                ExperienceYears = lawyer.ExperienceYears,
                Baio = lawyer.Bio

            };
        }
    }
}
