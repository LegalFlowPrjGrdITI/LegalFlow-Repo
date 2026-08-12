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

        Task<List<Lawyer>> GetLawyersForSearchAsync(
            CancellationToken cancellationToken = default);

        Task<(List<Lawyer> Lawyers, int TotalCount)> GetLawyersForSearchAsync(string? search,int pageNumber,int pageSize,CancellationToken cancellationToken = default);
        Task<(List<Lawyer> Lawyers, int TotalCount)> GetSearchableLawyersAsync(string? search,string? government,Guid? specializationId,int? minExperience,int? maxExperience,decimal? minRate,decimal? maxRate,bool? availability,int pageNumber,int pageSize, LawyerSortBy? sortBy,CancellationToken cancellationToken = default);
    }
}
