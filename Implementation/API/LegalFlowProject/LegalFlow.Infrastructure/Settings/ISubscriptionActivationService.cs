namespace LegalFlow.Application.IServices.Subscriptions;

public enum ActivationOutcome
{
    /// <summary>اتفعّل دلوقتي</summary>
    Activated,

    /// <summary>كان متفعّل قبل كده (نداء مكرر) — مش خطأ</summary>
    AlreadyActivated,

    /// <summary>Stripe بيقول إن الجلسة لسه مدفعتش</summary>
    NotPaid,

    /// <summary>الجلسة أو الفاتورة أو الخطة مش موجودة</summary>
    NotFound
}

public record ActivationResult(
    ActivationOutcome Outcome,
    string? PlanName = null,
    string? Message = null);

/// <summary>
/// تفعيل الاشتراك بعد نجاح الدفع.
/// بينداها مكانين: صفحة الرجوع من Stripe، والـ webhook.
/// لازم تكون idempotent لأن الاتنين ممكن يشتغلوا على نفس الجلسة.
/// </summary>
public interface ISubscriptionActivationService
{
    Task<ActivationResult> ActivateFromStripeSessionAsync(
        string sessionId,
        Guid? expectedUserId,
        CancellationToken cancellationToken = default);
}
