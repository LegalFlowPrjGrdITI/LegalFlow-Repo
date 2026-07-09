using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models
{
    public class Invoice
    {
        // ===== Primary Key =====
        public Guid Id { get; set; }

        // ===== Attributes =====
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGP";
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Issued;
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
        public string? PdfPath { get; set; }

        // ===== Relationships =====

        // Invoice M---1 Case ("has")
        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;

        // Invoice M---1 User (createdBy_userId)
        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
    }
    }

