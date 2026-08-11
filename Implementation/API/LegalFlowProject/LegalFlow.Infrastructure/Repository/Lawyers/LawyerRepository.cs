using DocumentFormat.OpenXml.InkML;
using LegalFlow.Infrastructure.IRepository.Lawyers;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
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


        #endregion
        public async Task<List<Lawyer>> GetLawyersForSearchAsync(
    CancellationToken cancellationToken = default)
        {
            return await dbContext.Lawyers
                .AsNoTracking()
                .Include(x => x.Reviews)
                .Include(x => x.lawyerSpecializations)
                    .ThenInclude(x => x.Specialization)
                .ToListAsync(cancellationToken);
        }

        public async Task<(List<Lawyer> Lawyers, int TotalCount)> GetLawyersForSearchAsync(
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken cancellationToken = default)
        {
            var query = dbContext.Lawyers
                .AsNoTracking()
                .Include(x => x.lawyerSpecializations)
                    .ThenInclude(x => x.Specialization)
                .Include(x => x.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.lawyerSpecializations.Any(ls =>
                        ls.Specialization.Name.Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var lawyers = await query
                .OrderBy(x => x.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (lawyers, totalCount);
        }

        public async Task<Lawyer?> GetLawyerDetailsAsync(Guid id)
        {
            return await _dbContext.Lawyers
                .Include(l => l.lawyerSpecializations)
                    .ThenInclude(ls => ls.Specialization)
                .Include(l => l.LawyerWorkingHours)
                .Include(l=> l.Qualification)
                .Include(l => l.Reviews)
                .ThenInclude(r => r.Client)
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

        public async Task<(List<Lawyer> Lawyers, int TotalCount)>
       GetSearchableLawyersAsync(
           string? search,
           string? government,
           Guid? specializationId,
           int? minExperience,
           int? maxExperience,
           decimal? minRate,
           decimal? maxRate,
           bool? availability,
           int pageNumber,
           int pageSize,
           LawyerSortBy? sortBy,
           CancellationToken cancellationToken = default)
        {
            var query = dbContext.Lawyers
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.lawyerSpecializations)
                    .ThenInclude(x => x.Specialization)
                .Include(x => x.Reviews)
                .AsQueryable();


            // =========================
            // Search
            // =========================

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.lawyerSpecializations.Any(ls =>
                        ls.Specialization.Name.Contains(search)));
            }


            // =========================
            // Government
            // =========================

            if (!string.IsNullOrWhiteSpace(government))
            {
                query = query.Where(x =>
                    x.Government == government);
            }


            // =========================
            // Specialization
            // =========================

            if (specializationId.HasValue)
            {
                query = query.Where(x =>
                    x.lawyerSpecializations.Any(ls =>
                        ls.SpecializationId == specializationId.Value));
            }


            // =========================
            // Experience
            // =========================

            if (minExperience.HasValue)
            {
                query = query.Where(x =>
                    x.ExperienceYears >= minExperience.Value);
            }

            if (maxExperience.HasValue)
            {
                query = query.Where(x =>
                    x.ExperienceYears <= maxExperience.Value);
            }


            // =========================
            // Rate
            // =========================

            if (minRate.HasValue)
            {
                query = query.Where(x =>
                    x.Rate >= minRate.Value);
            }

            if (maxRate.HasValue)
            {
                query = query.Where(x =>
                    x.Rate <= maxRate.Value);
            }


            // =========================
            // Availability
            // =========================

            if (availability.HasValue)
            {
                query = query.Where(x =>
                    x.Availability == availability.Value);
            }


            // =========================
            // Total Count
            // =========================

            var totalCount =
                await query.CountAsync(cancellationToken);


            // =========================
            // Sorting
            // =========================

            query = sortBy switch
            {
                LawyerSortBy.HighestRating =>
                    query.OrderByDescending(x => x.Rate),

                LawyerSortBy.MostExperienced =>
                    query.OrderByDescending(x => x.ExperienceYears),

                _ =>
                    query.OrderBy(x => x.Name)
            };


            // =========================
            // Pagination
            // =========================

            var lawyers = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);


            return (lawyers, totalCount);
        }
    }
}
