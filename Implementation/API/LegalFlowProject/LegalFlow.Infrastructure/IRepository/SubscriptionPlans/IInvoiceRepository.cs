using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Infrastructure.IRepository.Invoices;

public interface IInvoiceRepository
{
    Task AddAsync(
        InvoicePlan invoice,
        CancellationToken cancellationToken = default);

    Task<InvoicePlan?> GetByStripeCheckoutSessionIdAsync(
    string sessionId,
    CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InvoicePlan>> GetMyInvoicesAsync(
    Guid userId,
    CancellationToken cancellationToken = default);
}