namespace LegalFlow.Application.DTOs.Subscriptions;

public record InvoiceDto(
    Guid Id,
    string InvoiceNumber,
    Guid? SubscriptionId,
    decimal Amount,
    decimal TaxAmount,
    decimal TotalAmount,
    string Currency,
    string Status,
    DateTime IssueDate,
    DateTime? PaidAt,
    string? StripePaymentIntentId,
    string? StripeCheckoutSessionId,
    string? ReceiptUrl);