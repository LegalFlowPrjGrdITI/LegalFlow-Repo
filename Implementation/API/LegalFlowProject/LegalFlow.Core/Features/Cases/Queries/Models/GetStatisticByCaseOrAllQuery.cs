using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Cases.Queries.Models
{
    public class GetStatisticByCaseOrAllQuery:IRequest<Response<List<GetStatisticByCaseOrAllResponse>>>
    {

      public Guid? Id { get; set;  }

    }
}
