using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Entities.Models;

namespace LegalFlow.Infrastructure.IRepository.Lawyers
{
    public interface ILawyerRepository:IGenericRepository<Lawyer>
    {

        void DeleteLawyerSpecializations(
    IEnumerable<LawyerSpecialization> specializations);

        void AddLawyerSpecialization(
    LawyerSpecialization specialization);

        void DeleteLawyerWorkingHours(
    IEnumerable<LawyerWorkingHours> workingHours);

        void AddLawyerWorkingHour(
            LawyerWorkingHours workingHour);

        void DeleteQualifications(
    IEnumerable<Qualification> qualifications);

        void AddQualification(
            Qualification qualification);

        Task<Lawyer?> GetLawyerDetailsAsync(Guid id);
        Task<List<Lawyer>> GetAllAsync(string? name, Guid? specializationId, int? minYears,
            int? maxYears);

    }
}
