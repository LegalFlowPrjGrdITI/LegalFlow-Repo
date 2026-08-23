using LegalFlow.Entities.Helpers;
﻿using System.ComponentModel.DataAnnotations;

namespace LegalFlow.Entities.Models.SubscriptionPlans;

public enum InvoiceStatus
{
    Pending = 1,   // معلقة (قبل إتمام الدفع)
    Paid = 2,      // مدفوعة (تُفعل الاشتراك فوراً)
    Failed = 3,    // فشلت عملية الدفع
    Refunded = 4   // تم استرجاع المبلغ
}
public enum UsageType
{
    AiChat = 1,       // محادثات الشات العادية
    DocumentAnalysis = 2 // تحليل/رفع الملفات
}
/// <summary>
/// خطة الاشتراك المتاحة (خاصة بالمحامي أو العميل)
/// </summary>
public class SubscriptionPlan : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty; // Free, Professional, Enterprise

    public decimal Price { get; set; } // 0, 499, 999

    public int DailyAiQuota { get; set; }

    // حدود القياس موحدة بالبايت
    public long MaxFileSizeInBytes { get; set; }
    public long StorageLimitInBytes { get; set; }

    public bool IsActive { get; set; } = true;

    // true = خطة للمحامين | false = خطة للعملاء
    public bool IsLawyer { get; set; } = true;

    // مدير النظام الذي أنشأ هذه الخطة
    public Guid? CreatedByAdminId { get; set; }
    public Admin? CreatedByAdmin { get; set; }
    public int DailyDocumentAnalysisQuota { get; set; }
    // Navigation Properties
    public ICollection<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
}

/// <summary>
/// اشتراك المستخدم الحالي
/// </summary>
public class UserSubscription
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }

    // عند نجاح الدفع عبر Stripe يتحول فوراً إلى true
    public bool IsActive { get; set; } = true;

    // التجديد المالي التلقائي عبر الفيزا
    public bool AutoRenew { get; set; } = true;
    public DateTime? CancelledAt { get; set; }

    [MaxLength(250)]
    public string? CancellationReason { get; set; }

    // Navigation Properties
    public ICollection<InvoicePlan> Invoices { get; set; } = new List<InvoicePlan>();
}

/// <summary>
/// تتبع استهلاك الـ AI اليومي للمستخدم
/// </summary>
public class UserDailyUsage
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // التاريخ فقط للتعامل مع المناطق الزمنية
    public DateOnly Date { get; set; } = UsageClock.Today;

    public int RequestCount { get; set; }
    public int DocumentAnalysisCount { get; set; }
    public DateTime? BlockedUntil { get; set; }
}

/// <summary>
/// ملفات المستخدم وتتبع الحجم
/// </summary>
public class UserFile
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// سجل الفواتير والدفع والمربوط بـ Stripe
/// </summary>
public class InvoicePlan
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid? SubscriptionId { get; set; }
    public UserSubscription? Subscription { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty; // مثال: #INV-2026-001

    // المبالغ المالية والضرائب
    public decimal Amount { get; set; }       // المبلغ الأساسي
    public decimal TaxAmount { get; set; }    // قيمة الضريبة المضافة
    public decimal TotalAmount { get; set; }  // الإجمالي

    [MaxLength(3)]
    public string Currency { get; set; } = "SAR";

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    // --- بيانات الربط المباشر مع Stripe ---
    [MaxLength(150)]
    public string? StripePaymentIntentId { get; set; }

    [MaxLength(150)]
    public string? StripeCheckoutSessionId { get; set; }

    [MaxLength(150)]
    public string? StripeCustomerId { get; set; }

    [MaxLength(150)]
    public string? StripeSubscriptionId { get; set; }

    // تفاصيل كارت/طريقة الدفع
    [MaxLength(50)]
    public string? PaymentMethodType { get; set; } // card, apple_pay

    [MaxLength(10)]
    public string? CardLast4 { get; set; }

    [MaxLength(50)]
    public string? CardBrand { get; set; }

    // الإيصال وتتبع الأخطاء
    public string? ReceiptUrl { get; set; }

    [MaxLength(100)]
    public string? FailureCode { get; set; }

    public string? FailureMessage { get; set; }
}