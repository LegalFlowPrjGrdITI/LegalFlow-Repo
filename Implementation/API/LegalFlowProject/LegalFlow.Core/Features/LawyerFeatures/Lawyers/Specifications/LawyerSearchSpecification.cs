using LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerSummaries;
using LegalFlow.Infrastructure.Filters.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Specifications;



    public class LawyerSearchSpecification : BaseSpecification<Lawyer>
    {
        public LawyerSearchSpecification(Filter filter)
        {
            AddCriteria(lawyer =>
                // Name search
                (string.IsNullOrEmpty(filter.LawyerName) ||
                    lawyer.UserName.Contains(filter.LawyerName)) &&

                // Office name
                (string.IsNullOrEmpty(filter.OfficeName) ||
                    lawyer.OfficeName.Contains(filter.OfficeName)) &&

                // Bar number (exact match)
                (string.IsNullOrEmpty(filter.BarNumber) ||
                    lawyer.BarNumber == filter.BarNumber) &&

                // Availability
                (!filter.Availability.HasValue ||
                    lawyer.Availability == filter.Availability) &&

                // Rate range
                (!filter.MinRate.HasValue ||
                    lawyer.Rate >= filter.MinRate) &&

                (!filter.MaxRate.HasValue ||
                    lawyer.Rate <= filter.MaxRate) &&

                // Experience years (minimum)
                (!filter.ExperienceYears.HasValue ||
                    lawyer.ExperienceYears >= filter.ExperienceYears) &&

                // Bio
                (string.IsNullOrEmpty(filter.Bio) ||
                    lawyer.Bio.Contains(filter.Bio)) &&

                // Qualifications
                (string.IsNullOrEmpty(filter.Qualifications) ||
                    lawyer.Qualifications.Contains(filter.Qualifications)) 

                //// Specializations (many-to-many)
                //(filter.Specializations.Count == 0 ||
                //    lawyer.Specializations.Any(s => filter.Specializations.Contains(s.Id)))
            );
        }
    }

