using LegalFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.Cases.Queries.Models
{
    public class GetStatisticByCaseOrAllResponse
    {
        public CaseStatus Status { get; set; }
        public int Count { get; set; }
    }
}
