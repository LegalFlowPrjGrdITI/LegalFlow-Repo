using DocumentFormat.OpenXml.InkML;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.Lawyers
{
    public class LawyerRepository:GenericRepository<Lawyer>,ILawyerRepository
    {

        #region Constructors
        protected readonly AppDbContext dbContext;
        public LawyerRepository(AppDbContext dbContext):base(dbContext) 
        {
            this.dbContext = dbContext;



        }
        //public async Task<List<Lawyer>> GetAllAsync()
        //{
        //    return await dbContext.Lawyers
        // .Include(l => l.Specializations)
        // .AsNoTracking()
        // .ToListAsync();


        //}


        public async Task<List<Lawyer>> GetAllAsync( string? name, Guid? specializationId,int? minYears,
            int? maxYears) {
            IQueryable<Lawyer> query = dbContext.Lawyers
                //.Include(l => l.Specializations)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(l => l.Name.Contains(name));
            }

            //if (specializationId.HasValue)
            //{
            //    query = query.Where(l =>
            //        l.Specializations.Any(s => s.Id == specializationId.Value));
            //}

            if (minYears.HasValue)
            {
                query = query.Where(l => l.ExperienceYears >= minYears.Value);
            }

            if (maxYears.HasValue)
            {
                query = query.Where(l => l.ExperienceYears <= maxYears.Value);
            }

            return await query.ToListAsync();
        }
        #endregion


        public async Task<Lawyer?> GetLawyerDetailsAsync(Guid id)
        {
            return await _dbContext.Lawyers
                .Include(l => l.lawyerSpecializations)
                    .ThenInclude(ls => ls.Specialization)
                .Include(l => l.LawyerWorkingHours)
                .Include(l=> l.Qualification)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public void DeleteLawyerSpecializations(
       IEnumerable<LawyerSpecialization> specializations)
        {
            _dbContext.LawyerSpecializations
                .RemoveRange(specializations);
        }

        public void AddLawyerSpecialization(
    LawyerSpecialization specialization)
        {
            _dbContext.LawyerSpecializations.Add(specialization);
        }


        public void DeleteLawyerWorkingHours(
    IEnumerable<LawyerWorkingHours> workingHours)
        {
            _dbContext.LawyerWorkingHours
                .RemoveRange(workingHours);
        }

        public void AddLawyerWorkingHour(
            LawyerWorkingHours workingHour)
        {
            _dbContext.LawyerWorkingHours
                .Add(workingHour);
        }

        public void DeleteQualifications(
    IEnumerable<Qualification> qualifications)
        {
            _dbContext.Qualifications.RemoveRange(qualifications);
        }

        public void AddQualification(
            Qualification qualification)
        {
            _dbContext.Qualifications.Add(qualification);
        }

    }
}
