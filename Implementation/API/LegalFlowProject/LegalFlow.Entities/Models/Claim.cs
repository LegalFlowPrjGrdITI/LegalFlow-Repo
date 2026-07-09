using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Entities.Models.Case;


namespace LegalFlow.Entities.Models
{
    public class Claim:BaseEntity
    {
        public string Subject { get; set; } = string.Empty;
        public string? Facts { get; set; }
        public string? Requests { get; set; }
        public decimal? Amount { get; set; }

        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }
}
