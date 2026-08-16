
public interface IStripeWebhookService
{
    Task HandleWebhookAsync(
        string json,
        string signature,
        CancellationToken cancellationToken = default);
}