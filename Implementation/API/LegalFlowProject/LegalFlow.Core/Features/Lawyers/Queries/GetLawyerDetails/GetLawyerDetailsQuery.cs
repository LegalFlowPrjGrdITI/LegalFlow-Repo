using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;
using Microsoft.Extensions.DataIngestion;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Lawyers.Queries.GetLawyerDetails
{
  

    public record GetLawyerDetailsQuery(Guid id) : IRequest<Response<LawyerDetails>>;

}
