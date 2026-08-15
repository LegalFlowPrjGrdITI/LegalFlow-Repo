//using LegalFlow.Entities.Models.SubscriptionPlans;
//using Microsoft.Extensions.Options;
//using Stripe;
//using Stripe.Checkout;


//public class StripeWebhookService : IStripeWebhookService
//{
//    private readonly StripeSettings _settings;
//    private readonly IRepositoryManager _repositoryManager;

//    public StripeWebhookService(
//        IOptions<StripeSettings> options,
//        IRepositoryManager repositoryManager)
//    {
//        _settings = options.Value;
//        _repositoryManager = repositoryManager;
//    }

//    public async Task HandleWebhookAsync(
//        string json,
//        string signature,
//        CancellationToken cancellationToken = default)
//    {
//        // =========================================================
//        // 1. Verify Stripe Signature
//        // =========================================================

//        var stripeEvent =
//            EventUtility.ConstructEvent(
//                json,
//                signature,
//                _settings.WebhookSecret);

//        // =========================================================
//        // 2. Handle Event
//        // =========================================================

//        switch (stripeEvent.Type)
//        {
//            case EventTypes.CheckoutSessionCompleted:

//                await HandleCheckoutSessionCompletedAsync(
//                    stripeEvent,
//                    cancellationToken);

//                break;

//            default:
//                // Events that we don't need currently
//                break;
//        }
//    }

//    private async Task HandleCheckoutSessionCompletedAsync(
//        Event stripeEvent,
//        CancellationToken cancellationToken)
//    {
//        // =========================================================
//        // 3. Get Checkout Session
//        // =========================================================

//        var session =
//            stripeEvent.Data.Object as Session;

//        if (session is null)
//            return;

//        // =========================================================
//        // 4. Make sure payment was actually completed
//        // =========================================================

//        if (session.PaymentStatus != "paid")
//            return;

//        // =========================================================
//        // 5. Get Stripe Checkout Session ID
//        // =========================================================

//        var sessionId = session.Id;

//        if (string.IsNullOrWhiteSpace(sessionId))
//            return;

//        // =========================================================
//        // 6. Find Pending Invoice
//        // =========================================================

//        var invoice =
//            await _repositoryManager.InvoiceRepository
//                .GetByStripeCheckoutSessionIdAsync(
//                    sessionId,
//                    cancellationToken);

//        if (invoice is null)
//        {
//            throw new InvalidOperationException(
//                $"Invoice not found for Stripe Checkout Session: {sessionId}");
//        }

//        // =========================================================
//        // 7. Idempotency
//        // =========================================================

//        if (invoice.Status == InvoiceStatus.Paid)
//        {
//            return;
//        }

//        // =========================================================
//        // 8. Get Plan
//        // =========================================================

//        // IMPORTANT:
//        // At this point SubscriptionId is null because
//        // subscription is created only after successful payment.

//        var plan =
//            await _repositoryManager.SubscriptionRepository
//                .GetPlanForInvoiceAsync(
//                    invoice.Id,
//                    cancellationToken);

//        if (plan is null)
//        {
//            throw new InvalidOperationException(
//                $"Subscription plan not found for Invoice: {invoice.Id}");
//        }

//        // =========================================================
//        // 9. Start Transaction
//        // =========================================================

//        await using var transaction =
//            await _repositoryManager.BeginTransactionAsync();

//        try
//        {
//            // =====================================================
//            // 10. Deactivate Current Subscription
//            // =====================================================

//            await _repositoryManager.SubscriptionRepository
//                .DeactivateCurrentSubscriptionAsync(
//                    invoice.UserId,
//                    cancellationToken);

//            // =====================================================
//            // 11. Create Paid Subscription
//            // =====================================================

//            var subscription = new UserSubscription
//            {
//                Id = Guid.NewGuid(),

//                UserId = invoice.UserId,

//                PlanId = plan.Id,

//                StartDate = DateTime.UtcNow,

//                IsActive = true,

//                // We can change this later when implementing
//                // Stripe recurring subscriptions.
//                AutoRenew = false
//            };

//            await _repositoryManager.SubscriptionRepository
//                .AddSubscriptionAsync(
//                    subscription,
//                    cancellationToken);

//            // =====================================================
//            // 12. Update Invoice
//            // =====================================================

//            invoice.Status = InvoiceStatus.Paid;

//            invoice.PaidAt = DateTime.UtcNow;

//            invoice.SubscriptionId = subscription.Id;

//            invoice.StripePaymentIntentId =
//                session.PaymentIntentId;

//            // =====================================================
//            // 13. Save
//            // =====================================================

//            await _repositoryManager.SaveChangesAsync();

//            // =====================================================
//            // 14. Commit
//            // =====================================================

//            await _repositoryManager.CommitAsync();
//        }
//        catch
//        {
//            await _repositoryManager.RollBackAsync();

//            throw;
//        }
//    }
//}