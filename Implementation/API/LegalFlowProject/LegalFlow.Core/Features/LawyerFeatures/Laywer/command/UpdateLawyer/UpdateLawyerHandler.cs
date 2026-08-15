using LegalFlow.Entities.Models;
using LegalFlow.Infrastructure.Repository.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Laywer.command.UpdateLawyer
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
               // lawyer.lawyerSpecializations.Clear();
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

                var oldSpecializations =
         lawyer.lawyerSpecializations.ToList();

                // Delete old specializations
                repositoryManager.LawyerRepository
                    .DeleteLawyerSpecializations(oldSpecializations);

                var oldWorkingHours =
                 lawyer.LawyerWorkingHours.ToList();

                repositoryManager.LawyerRepository
                    .DeleteLawyerWorkingHours(oldWorkingHours);


                var oldQualifications =
                  lawyer.Qualification.ToList();

                repositoryManager.LawyerRepository
                    .DeleteQualifications(oldQualifications);

                // Save deletion first
                await repositoryManager.SaveChangesAsync();

                // Add new specializations
                foreach (var specializationId in request.Specialties)
                {
                    repositoryManager.LawyerRepository
                        .AddLawyerSpecialization(
                            new LawyerSpecialization
                            {
                                Id = Guid.NewGuid(),
                                LawyerId = lawyer.Id,
                                SpecializationId = specializationId,
                                CreatedAt = DateTime.UtcNow
                            });
                }

                foreach (var workingHour in request.WorkingHours)
                {
                    repositoryManager.LawyerRepository
                        .AddLawyerWorkingHour(
                            new LawyerWorkingHours
                            {
                                LawyerId = lawyer.Id,
                                DayOfWeek = workingHour.DayOfWeek,
                                StartTime = workingHour.StartTime,
                                EndTime = workingHour.EndTime,
                                IsWorking = workingHour.IsWorking
                            });
                }


             

                foreach (var qualification in request.Qualification)
                {
                    repositoryManager.LawyerRepository
                        .AddQualification(
                            new Qualification
                            {
                               
                                Name = qualification.Name,
                                Location = qualification.Location,
                                LawyerId = lawyer.Id,
                               
                            });
                }

                //await repositoryManager.SaveChangesAsync();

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
