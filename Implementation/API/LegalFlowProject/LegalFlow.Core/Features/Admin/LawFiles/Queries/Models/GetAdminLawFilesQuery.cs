using LegalFlow.Core.Features.Admin.LawFiles.Results;
using System;
using System.Collections.Generic;
using System.Text;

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
