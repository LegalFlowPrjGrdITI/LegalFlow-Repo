using System.ComponentModel.DataAnnotations;

namespace LegalFlow.Entities.Models.SubscriptionPlans;

public class SubscriptionPlan : BaseEntity
{
    public string Name { get; set; } = string.Empty; // Free, Professional, Enterprise

    public decimal Price { get; set; } // 0, 499, 999

    public int DailyAiQuota { get; set; }

    public long MaxFileSizeInMB { get; set; }

    public long StorageLimitInMB { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsLawyer { get; set; } = true;

    public Admin Admin { get; set; }

    // Navigation Properties
    public ICollection<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
}

public class UserSubscription
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public Guid PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UserDailyUsage
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public DateTime Date { get; set; }

    public int RequestCount { get; set; }

    public DateTime? BlockedUntil { get; set; }
}

public class UserFile
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public enum InvoiceStatus
{
    Pending = 1,   // معلقة
    Paid = 2,      // مدفوعة
    Failed = 3,    // فشلت عملية الدفع
    Refunded = 4   // تم استرجاع المبلغ
}

public class InvoicePlan
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public Guid SubscriptionId { get; set; }
    public UserSubscription Subscription { get; set; } = null!;

    public string InvoiceNumber { get; set; } = string.Empty; // مثال: #INV-2026-001

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "SAR"; // ر.س

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    // معرّف المعاملة من بوابات الدفع (Moyasar, Tap, Stripe, etc.)
    [MaxLength(100)]
    public string? PaymentTransactionId { get; set; }
}