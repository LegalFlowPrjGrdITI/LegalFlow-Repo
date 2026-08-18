using LegalFlow.Core.Features.Admin.LawFiles.Results;

namespace LegalFlow.Core.Features.Admin.LawFiles.Queries.Models
{
    public class GetAdminLawFilesQuery
        : IRequest<PaginatedResult<AdminLawFileDto>>
    {

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }

    }
}
