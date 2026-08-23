public record StripeCheckoutResult(
    string SessionId,
    string CheckoutUrl);

/// <summary>حالة جلسة دفع في Stripe</summary>
public record StripeSessionStatus(
    string SessionId,
    bool IsPaid,
    Guid? InvoiceId,
    Guid? PlanId,
    string? PaymentIntentId,
    string? CustomerId);
