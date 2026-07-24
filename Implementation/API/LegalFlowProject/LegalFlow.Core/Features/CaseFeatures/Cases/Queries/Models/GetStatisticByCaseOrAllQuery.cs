using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models
{
    public class GetStatisticByCaseOrAllQuery:IRequest<Response<List<GetStatisticByCaseOrAllResponse>>>
    {

      public Guid? Id { get; set;  }

    }
}
