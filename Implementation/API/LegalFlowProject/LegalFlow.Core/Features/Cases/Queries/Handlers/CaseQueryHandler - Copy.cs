
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using LegalFlow.Core.Features.Lawyers.Specifications;

namespace LegalFlow.Core.Features.Cases.Queries.Handlers
{
    public class caseStatisticCaseQueryHandler : IRequestHandler<GetStatisticByCaseOrAllQuery, Response<List<GetStatisticByCaseOrAllResponse>>>
     
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;

        public caseStatisticCaseQueryHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IMapper mapper,
            IRepositoryManager repositoryManager) 
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<List<GetStatisticByCaseOrAllResponse>>> Handle(GetStatisticByCaseOrAllQuery request, CancellationToken cancellationToken)
        {
            var caseStatisic = _repositoryManager.CaseRepository
                                          .GetTableNoTracking()
                                           .Where(c=> !request.Id.HasValue || c.Id== request.Id)
                                          .GroupBy(c => c.Status)
                                           .Select(g => new GetStatisticByCaseOrAllResponse
                                           {
                                               Status = g.Key,
                                               Count = g.Count()
                                           })
                                           .ToList();

            if (!caseStatisic.Any())
            {
                return new Response<List<GetStatisticByCaseOrAllResponse>>(
                    
                    "No cases statistics found.",
                    false)
                { StatusCode=HttpStatusCode.NotFound};
            }


           

            return new Response<List<GetStatisticByCaseOrAllResponse>>(caseStatisic,
                "Case statistics retrieved successfully."
                    )
            { StatusCode=HttpStatusCode.OK};
        }

     
       
    }
}
