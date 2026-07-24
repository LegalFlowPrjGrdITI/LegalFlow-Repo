using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Infrastructure.IRepository.ILawyerReprository;

namespace LegalFlow.Core.Features.Laywer.query.GetLawyerById
{
    internal class GetLawyerByIdHandler : IRequestHandler<GetLawyerByIdQuery, GetLawyerByIdResponse>
    {

        private readonly ILawyerRepository _lawyerRepository;

        public GetLawyerByIdHandler(ILawyerRepository lawyerRepository)
        {
            _lawyerRepository = lawyerRepository;
        }

        public async Task<GetLawyerByIdResponse> Handle(
            GetLawyerByIdQuery request,
            CancellationToken cancellationToken)
        {
            var lawyer = await _lawyerRepository.GetByIdAsync(request.Id);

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
