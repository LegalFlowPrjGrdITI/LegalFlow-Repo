using LegalFlow.Infrastructure.Repository.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Laywer.command.UpdateLawyer
{
    internal class UpdateLawyerHandler : IRequestHandler<UpdateLawyerCommand, bool>
    {
        private readonly IRepositoryManager repositoryManager;

        public UpdateLawyerHandler(IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }

        public async Task<bool> Handle(
            UpdateLawyerCommand request,
            CancellationToken cancellationToken)
        {


            //var lawyer = await repositoryManager.LawyerRepository.GetByIdAsync(request.Id);
            try
            {
                Console.WriteLine("Before GetById");

                var lawyer = await repositoryManager.LawyerRepository.GetByIdAsync(request.Id);

                Console.WriteLine("After GetById");

                if (lawyer == null)
                    return false;

                lawyer.Name = request.Name;
                lawyer.Email = request.Email;
                lawyer.PhoneNumber = request.PhoneNumber;
                lawyer.OfficeName = request.OfficeName;
                lawyer.BarNumber = request.BarNumber;
                lawyer.ExperienceYears = request.ExperienceYears;
                lawyer.Bio = request.Baio;


              
            await repositoryManager.LawyerRepository.UpdateAsync(lawyer);
            
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }

            await repositoryManager.SaveChangesAsync();

            return true;
        }
        }
}
