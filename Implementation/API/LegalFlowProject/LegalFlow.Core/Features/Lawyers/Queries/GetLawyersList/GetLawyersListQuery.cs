using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;
using Microsoft.Extensions.DataIngestion;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Lawyers.Queries.GetLawyersList
{


    public record GetLawyersListAssignQuery(string? id=null) :IRequest<Response<List<LawyersList>>>;

}
