namespace LegalFlow.Application.Common.Interfaces;

public interface IStripeService
{
    Task<StripeCheckoutResult> CreateCheckoutSessionAsync(
        Guid invoiceId,
        Guid planId,
        string planName,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// بيسأل Stripe مباشرة عن حالة جلسة الدفع.
    /// بنستخدمها عند رجوع المستخدم من صفحة الدفع، عشان منعتمدش على الـ webhook
    /// (اللي مش بيوصل للـ localhost أصلاً).
    /// </summary>
    Task<StripeSessionStatus?> GetSessionStatusAsync(
        string sessionId,
        CancellationToken cancellationToken = default);
}
