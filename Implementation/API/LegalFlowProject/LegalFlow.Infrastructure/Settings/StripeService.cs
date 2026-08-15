
using Stripe;
using Stripe.Checkout;

namespace LegalFlow.Infrastructure.Services.Stripe;

public class StripeService : IStripeService
{
    private readonly StripeSettings _settings;

    public StripeService(
        IOptions<StripeSettings> options)
    {
        _settings = options.Value;
    }

    public async Task<StripeCheckoutResult> CreateCheckoutSessionAsync(
        Guid invoiceId,
        string planName,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        StripeConfiguration.ApiKey = _settings.SecretKey;

        var options = new SessionCreateOptions
        {
            Mode = "payment",

            SuccessUrl =
                $"{_settings.SuccessUrl}?invoiceId={invoiceId}",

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

                        UnitAmount =
                            (long)Math.Round(amount * 100),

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
                ["InvoiceId"] = invoiceId.ToString()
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
}