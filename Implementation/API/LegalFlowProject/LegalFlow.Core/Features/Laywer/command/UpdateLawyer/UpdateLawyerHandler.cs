using LegalFlow.Infrastructure.IRepository.ILawyerReprository;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.command.UpdateLawyer
{
    internal class UpdateLawyerHandler : IRequestHandler<UpdateLawyerCommand, bool>
    {
        private readonly ILawyerRepository _lawyerRepository;

        public UpdateLawyerHandler(ILawyerRepository lawyerRepository)
        {
            _lawyerRepository = lawyerRepository;
        }

        public async Task<bool> Handle(
            UpdateLawyerCommand request,
            CancellationToken cancellationToken)
        {
            var lawyer = await _lawyerRepository.GetByIdAsync(request.Id);

            if (lawyer == null)
                return false;

            lawyer.Name = request.Name;
            lawyer.Email = request.Email;
            lawyer.PhoneNumber = request.PhoneNumber;
            lawyer.OfficeName = request.OfficeName;
            lawyer.BarNumber = request.BarNumber;
            lawyer.ExperienceYears = request.ExperienceYears;
            lawyer.Bio = request.Baio;
            

            await _lawyerRepository.UpdateAsync(lawyer);
            await _lawyerRepository.SaveChangesAsync();

            return true;
        }
    }
}
