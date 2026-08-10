using LegalFlow.Entities.Models;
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

                var lawyer = await repositoryManager.LawyerRepository.GetLawyerDetailsAsync(request.Id);
                lawyer.lawyerSpecializations.Clear();
                Console.WriteLine("After GetById");

                if (lawyer == null)
                    return false;

                lawyer.Name = request.Name;
                lawyer.Email = request.Email;
                lawyer.PhoneNumber = request.PhoneNumber;
                lawyer.BarNumber = request.BarNumber;
                lawyer.ExperienceYears = request.ExperienceYears;
                lawyer.Bio = request.Baio;

                lawyer.OfficeName = request.OfficeName;
                lawyer.Government = request.Govern;
                lawyer.OfficeAddress = request.OfficeAddress;
                lawyer.OfficePhone = request.OfficePhone;

                foreach (var specializationId in request.Specialties)
                {
                    lawyer.lawyerSpecializations.Add(new LawyerSpecialization
                    {
                        Id = Guid.NewGuid(),
                        LawyerId = lawyer.Id,
                        SpecializationId = specializationId,
                        CreatedAt = DateTime.UtcNow
                    });
                }


                //   await repositoryManager.LawyerRepository.UpdateAsync(lawyer);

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
