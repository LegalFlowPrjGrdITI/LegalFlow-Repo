using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Entities.Models.Case;


namespace LegalFlow.Entities.Models
{
    public class CaseParty:BaseEntity
    {
       public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }
}