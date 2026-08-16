namespace LegalFlow.Application.Common.Interfaces;

public interface IStripeService
{
    Task<StripeCheckoutResult> CreateCheckoutSessionAsync(
        Guid invoiceId,
        string planName,
        decimal amount,
        string currency,
        CancellationToken cancellationToken = default);
}