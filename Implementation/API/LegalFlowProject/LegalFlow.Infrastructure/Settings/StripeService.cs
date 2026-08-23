using Stripe;
using Stripe.Checkout;
using StripeSession = Stripe.Checkout.Session;

namespace LegalFlow.Infrastructure.Services.Stripe;

public class StripeService : IStripeService
{
    private const string InvoiceIdKey = "InvoiceId";
    private const string PlanIdKey = "PlanId";

    private readonly StripeSettings _settings;

    public StripeService(IOptions<StripeSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<StripeCheckoutResult> CreateCheckoutSessionAsync(
        Guid invoiceId,
        Guid planId,
        string planName,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        StripeConfiguration.ApiKey = _settings.SecretKey;

        var options = new SessionCreateOptions
        {
            Mode = "payment",

            // بنمرر session_id عشان صفحة النجاح تقدر تتحقق من الدفع فورًا
            SuccessUrl =
                $"{_settings.SuccessUrl}?invoiceId={invoiceId}&session_id={{CHECKOUT_SESSION_ID}}",

            CancelUrl =
                $"{_settings.CancelUrl}?invoiceId={invoiceId}",

            ClientReferenceId = invoiceId.ToString(),

            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    Quantity = 1,

                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = currency.ToLowerInvariant(),

                        UnitAmount = (long)Math.Round(amount * 100),

                        ProductData =
                            new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = planName
                            }
                    }
                }
            },

            Metadata = new Dictionary<string, string>
            {
                [InvoiceIdKey] = invoiceId.ToString(),
                [PlanIdKey] = planId.ToString()
            }
        };

        var service = new SessionService();

        var session = await service.CreateAsync(
            options,
            cancellationToken: cancellationToken);

        return new StripeCheckoutResult(
            SessionId: session.Id,
            CheckoutUrl: session.Url);
    }

    public async Task<StripeSessionStatus?> GetSessionStatusAsync(
        string sessionId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        StripeConfiguration.ApiKey = _settings.SecretKey;

        var service = new SessionService();

        StripeSession session;

        try
        {
            session = await service.GetAsync(
                sessionId,
                cancellationToken: cancellationToken);
        }
        catch (StripeException)
        {
            // جلسة مش موجودة أو مفتاح غلط
            return null;
        }

        return MapSession(session);
    }

    internal static StripeSessionStatus MapSession(StripeSession session)
    {
        Guid? invoiceId = null;
        Guid? planId = null;

        if (session.Metadata is not null)
        {
            if (session.Metadata.TryGetValue(InvoiceIdKey, out var rawInvoiceId) &&
                Guid.TryParse(rawInvoiceId, out var parsedInvoiceId))
            {
                invoiceId = parsedInvoiceId;
            }

            if (session.Metadata.TryGetValue(PlanIdKey, out var rawPlanId) &&
                Guid.TryParse(rawPlanId, out var parsedPlanId))
            {
                planId = parsedPlanId;
            }
        }

        // fallback على ClientReferenceId لو الـ metadata ضاعت
        if (invoiceId is null &&
            Guid.TryParse(session.ClientReferenceId, out var referenceInvoiceId))
        {
            invoiceId = referenceInvoiceId;
        }

        return new StripeSessionStatus(
            SessionId: session.Id,
            IsPaid: string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase),
            InvoiceId: invoiceId,
            PlanId: planId,
            PaymentIntentId: session.PaymentIntentId,
            CustomerId: session.CustomerId);
    }
}
