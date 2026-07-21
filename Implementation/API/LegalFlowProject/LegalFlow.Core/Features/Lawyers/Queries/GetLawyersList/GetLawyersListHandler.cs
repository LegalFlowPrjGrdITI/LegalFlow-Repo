using DocumentFormat.OpenXml.Office2010.ExcelAc;
using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Lawyers.Queries.GetLawyersList;

internal class GetLawyersListHandler : IRequestHandler<GetLawyersListAssignQuery, Response<List<LawyersList>>>
{
    public IRepositoryManager _repositoryManager;
    public IMapper _mapper;
    public GetLawyersListHandler(IRepositoryManager manager, IMapper mapper)
    {

        _repositoryManager = manager;
        _mapper = mapper;
    }

    //public async Task<Response<LawyerDetails>> Handle(GetLawyersListQuery request, CancellationToken cancellationToken)
    //{


    //    var lawyer = await _repositoryManager.LawyerRepository.GetByIdAsync(request.id);

    //    if (lawyer == null)
    //    {
    //        return new Response<LawyerDetails>("Lawyer not found.");
    //    }

    //    var lawyerDto = _mapper.Map<LawyerDetails>(lawyer);

    //    return new Response<LawyerDetails>(
    //        lawyerDto,
    //        "Request completed successfully.");




    //}

   public async Task<Response<List<LawyersList>>>  Handle(GetLawyersListAssignQuery request, CancellationToken cancellationToken)
    {

        var lawyer =await  _repositoryManager.LawyerRepository.GetTableNoTracking().ToListAsync();

        if (lawyer == null  | lawyer?.Count()==0)
        {
            return new Response<List<LawyersList>>("no available lawyers.") { StatusCode=HttpStatusCode.NotFound};
        }

        var lawyerDto = _mapper.Map<List<LawyersList>>(lawyer);

        return new Response<List<LawyersList>>(
            lawyerDto,
            "Request completed successfully.")
        { StatusCode=HttpStatusCode.OK};


    }
}
