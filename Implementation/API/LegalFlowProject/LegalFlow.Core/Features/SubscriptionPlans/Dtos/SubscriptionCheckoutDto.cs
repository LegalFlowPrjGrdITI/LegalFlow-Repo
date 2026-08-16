namespace LegalFlow.Application.DTOs.Subscriptions;

public record SubscriptionCheckoutDto(
    Guid InvoiceId,
    Guid PlanId,
    string PlanName,
    decimal Amount,
    string Currency,
    string Status,
    string CheckoutUrl
);