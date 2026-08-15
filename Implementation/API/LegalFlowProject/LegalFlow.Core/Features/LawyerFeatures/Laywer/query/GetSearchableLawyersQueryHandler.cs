using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Laywer.query
{
    internal class GetSearchableLawyersQueryHandler : IRequestHandler<GetSearchableLawyersQuery, PaginatedResult<LawyerSearchDto>>
    {
        private readonly IRepositoryManager repositoryManager;

        public GetSearchableLawyersQueryHandler(IRepositoryManager repositoryManager)
        {
            this.repositoryManager = repositoryManager;
        }
        public async Task<PaginatedResult<LawyerSearchDto>> Handle(
    GetSearchableLawyersQuery request,
    CancellationToken cancellationToken)
        {
            var pageNumber = request.PageNumber < 1
                ? 1
                : request.PageNumber;

            var pageSize = request.PageSize < 1
                ? 10
                : Math.Min(request.PageSize, 100);

            var result = await repositoryManager
                .LawyerRepository
                .GetSearchableLawyersAsync(
                    request.Search,
                    request.Government,
                    request.SpecializationId,
                    request.MinExperience,
                    request.MaxExperience,
                    request.MinRate,
                    request.MaxRate,
                    request.Availability,
                    pageNumber,
                    pageSize,
                    request.SortBy,
                    cancellationToken);

            var data = result.Lawyers.Select(lawyer => new LawyerSearchDto
            {
                Id =lawyer.Id,
                Name = lawyer.Name,
                ImageUrl = lawyer.ImageUrl,
                Government = lawyer.Government,
                ExperienceYears = lawyer.ExperienceYears,
                Rate = lawyer.Rate,
                ReviewsCount = lawyer.Reviews.Count,
                Availability = lawyer.Availability,
                Bio = lawyer.Bio,

                Specializations = lawyer.lawyerSpecializations
                    .Select(x => x.Specialization.Name)
                    .ToList()

            }).ToList();

            return PaginatedResult<LawyerSearchDto>.Success(
                data,
                result.TotalCount,
                pageNumber,
                pageSize);
        }
    }
}
