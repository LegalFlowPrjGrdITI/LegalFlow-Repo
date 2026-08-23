public class StripeSettings
{
    public string SecretKey { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    public string SuccessUrl { get; set; } = string.Empty;

    public string CancelUrl { get; set; } = string.Empty;

    /// <summary>
    /// عملة الدفع. الافتراضي جنيه مصري.
    /// حسابات Stripe المسجّلة في دول معينة ممكن ترفض عملات معينة —
    /// لو حصل كده غيّرها من الإعدادات لـ USD من غير ما تلمس الكود.
    /// </summary>
    public string Currency { get; set; } = "EGP";
}
