using LegalFlow.Core.Features.Admin.LawFiles.Queries.Models;
using LegalFlow.Core.Features.Admin.LawFiles.Results;
using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Core.Wrappers;

namespace LegalFlow.Core.Features.Admin.LawFiles.Queries.Handlers
{
    public class GetAdminLawFilesQueryHandler :
        ResponseHandler,
        IRequestHandler<GetAdminLawFilesQuery, PaginatedResult<AdminLawFileDto>>
    {

        private readonly IRepositoryManager _repositoryManager;


        public GetAdminLawFilesQueryHandler(
            IRepositoryManager repositoryManager,
            IStringLocalizer<SharedResources> localizer)
            : base(localizer)
        {
            _repositoryManager = repositoryManager;
        }



        public async Task<PaginatedResult<AdminLawFileDto>> Handle(
            GetAdminLawFilesQuery request,
            CancellationToken cancellationToken)
        {


            var filesQuery = _repositoryManager
                .DocumentRepository
                .GetTableNoTracking()
                .Where(x =>
                    x.DocumentCategory != null &&
                    x.DocumentCategory.IsAdmin
                );



            // Search
            if (!string.IsNullOrEmpty(request.Search))
            {
                filesQuery = filesQuery.Where(x =>
                    x.FileName.Contains(request.Search)
                );
            }



            // Total Count before pagination
            var totalCount = await filesQuery
                .CountAsync(cancellationToken);



            // Pagination
            var files = await filesQuery

                .OrderByDescending(x => x.CreatedAt)

                .Skip(
                    (request.PageNumber - 1)
                    *
                    request.PageSize
                )

                .Take(request.PageSize)


                .Select(x => new AdminLawFileDto
                {
                    Id = x.Id,

                    FileName = x.FileName,

                    CategoryName = x.DocumentCategory!.Name,

                    Status = x.Status.ToString(),

                    FileSize = x.FileSize,

                    CreatedAt = x.CreatedAt
                })


                .ToListAsync(cancellationToken);



            return PaginatedResult<AdminLawFileDto>
                .Success(
                    files,
                    totalCount,
                    request.PageNumber,
                    request.PageSize
                );

        }

    }
}
