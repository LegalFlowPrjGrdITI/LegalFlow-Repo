using LegalFlow.Core.Features.LawyerFeatures.Lawyers.Specifications;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerSummaries
{

    internal class GetLawyerSummariesHandler : IRequestHandler<GetLawyerSummariesQuery, Response<GetLawyerSummariesDto>>
    {
        public IRepositoryManager _repositoryManager;
        public IMapper _mapper; 
        public GetLawyerSummariesHandler(IRepositoryManager manager,IMapper mapper) 
        {
        
            _repositoryManager= manager;
            _mapper= mapper;
        }
        public async Task<Response<GetLawyerSummariesDto>> Handle(GetLawyerSummariesQuery request, CancellationToken cancellationToken)
        {
            //LawyerSearchSpecification funcFilter = null;
            //if (request.Filter != null)
            //{
            //    funcFilter = new LawyerSearchSpecification(request.Filter);

            //}


            //var pagedResultLawyer= await _repositoryManager.LawyerRepository.GetPagedQuery(request.PageNumber, request.PageSize, funcFilter);

            //PagedResult<Lawyer> g;

            //GetLawyerSummariesDto  resultLawyerSummary=new GetLawyerSummariesDto(

            //   pageIndex:pagedResultLawyer.PageIndex,
            //  PageSize:pagedResultLawyer.PageSize,
            //  totalPages:pagedResultLawyer.TotalCount,
            //  lawyers : _mapper.Map<List<LawyerSummary>>(pagedResultLawyer.Items)

            //);



            //Response<GetLawyerSummariesDto> respone = new Response<GetLawyerSummariesDto>(resultLawyerSummary, "Request completed successfully.");

            //respone.StatusCode=HttpStatusCode.OK;




            //return respone;


            LawyerSearchSpecification? filter = request.Filter is null
       ? null
       : new LawyerSearchSpecification(request.Filter);

            var pagedResult = await _repositoryManager.LawyerRepository.GetPagedQuery(
                request.PageNumber,
                request.PageSize,
                filter);

            var result = new GetLawyerSummariesDto(
                pageIndex: pagedResult.PageIndex,
                 PageSize: pagedResult.PageSize,
                 totalCount: pagedResult.TotalCount,
                totalPages: pagedResult.TotalPages, // or TotalCount if that's what the DTO expects
                lawyers: _mapper.Map<List<LawyerSummary>>(pagedResult.Items));




            if (result==null) 
            {
                return new Response<GetLawyerSummariesDto>(
                   
                   "No Data")
                {
                    StatusCode = HttpStatusCode.NotFound
                };

            }

            return new Response<GetLawyerSummariesDto>(
                result,
                "Request completed successfully.")
            {
                StatusCode = HttpStatusCode.OK
            };


        }
    }
}
