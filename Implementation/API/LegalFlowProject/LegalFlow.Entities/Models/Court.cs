using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models
{
    public class Court:BaseEntity
    {
         public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }

         public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }
}
