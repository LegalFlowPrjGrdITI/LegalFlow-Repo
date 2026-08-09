using LegalFlow.Entities.Enums.Invoices;
using System;
using System.Collections.Generic;
using System.Text;


namespace LegalFlow.Entities.Models
{
    public class Invoice:BaseEntity
    {
       

        public string CreatedByUserId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public InvoiceStatus Status { get; set; }

        public DateTime IssuedAt { get; set; }

        public DateTime? PaidAt { get; set; }

        public string? PdfPath { get; set; }

        public string? Notes { get; set; }


        //relations 
        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }
}
