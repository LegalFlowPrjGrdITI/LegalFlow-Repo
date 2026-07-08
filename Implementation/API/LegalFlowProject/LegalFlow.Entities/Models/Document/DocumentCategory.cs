using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Document
{
    public class DocumentCategory:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
