using LegalFlow.Entities.Models;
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
            var lawyer = await repositoryManager.LawyerRepository.GetLawyerDetailsAsync(request.Id);


            if (lawyer == null)
                throw new KeyNotFoundException("Lawyer not found.");

            return new GetLawyerByIdResponse
            {
                Id = lawyer.Id,
                Name = lawyer.Name,
                ImageUrl = lawyer.ImageUrl,
                Status = lawyer.Status,
                Email = lawyer.Email,
                ImageUrl=lawyer.ImageUrl,
                PhoneNumber = lawyer.PhoneNumber,
                BarNumber = lawyer.BarNumber,
                available = lawyer.Availability,
                ExperienceYears = lawyer.ExperienceYears,
                Baio = lawyer.Bio,
                OfficeName = lawyer.OfficeName,
                Govern = lawyer.Government,
                OfficeAddress = lawyer.OfficeAddress,
                OfficePhone = lawyer.OfficePhone,
                Specialties = lawyer.lawyerSpecializations.Select(ls => ls.Specialization.Id).ToList(),
                qualificationResp = lawyer.Qualification.Select(x => new qualificationResponse
                {

                    Name = x.Name,
                    Location = x.Location,


                }).ToList(),


                lawyerReviewResp = lawyer.Reviews.Select(x => new LawyerReviewResp
                {

                    ClientName = x.Client.Name,
                    Rate = x.Rate,
                    Comment = x.Body,
                    CreatedAt = x.CreatedAt
                }).ToList(),


                LawyerWorkingHoursResponse = lawyer.LawyerWorkingHours.Select(x => new LawyerWorkingHoursResponse
                {
                    DayOfWeek = x.DayOfWeek,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    IsWorking = x.IsWorking
                })
                            .ToList()

                            

            };

           

        }


    }
}
