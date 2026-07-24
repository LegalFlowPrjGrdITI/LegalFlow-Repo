using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results
{
    public class GetStatisticByCaseOrAllResponse
    {
        public CaseStatus Status { get; set; }
        public int Count { get; set; }
    }
}
