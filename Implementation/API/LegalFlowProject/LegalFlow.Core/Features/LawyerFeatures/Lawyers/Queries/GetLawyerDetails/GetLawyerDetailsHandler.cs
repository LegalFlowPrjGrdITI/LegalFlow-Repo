using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerDetails;

internal class GetLawyersListHandler : IRequestHandler<GetLawyersListQuery, Response<LawyerDetails>>
{
    public IRepositoryManager _repositoryManager;
    public IMapper _mapper;
    public GetLawyersListHandler(IRepositoryManager manager, IMapper mapper)
    {

        _repositoryManager = manager;
        _mapper = mapper;
    }

    public async Task<Response<LawyerDetails>> Handle(GetLawyersListQuery request, CancellationToken cancellationToken)
    {


        var lawyer = await _repositoryManager.LawyerRepository.GetByIdAsync(request.id);

        if (lawyer == null)
        {
            return new Response<LawyerDetails>("Lawyer not found.");
        }

        var lawyerDto = _mapper.Map<LawyerDetails>(lawyer);

        return new Response<LawyerDetails>(
            lawyerDto,
            "Request completed successfully.");




    }
}
