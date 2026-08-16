using LegalFlow.Entities.Models.SubscriptionPlans;
using LegalFlow.Infrastructure.IRepository.Invoices;
using LegalFlow.Infrastructure.Repository.Base;

namespace LegalFlow.Infrastructure.Repository.Invoices;

public class InvoiceRepository
    : GenericRepository<InvoicePlan>,
      IInvoiceRepository
{
    public InvoiceRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task AddAsync(
        InvoicePlan invoice,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.InvoicePlans.AddAsync(
            invoice,
            cancellationToken);
    }
    public async Task<InvoicePlan?> GetByStripeCheckoutSessionIdAsync(
    string sessionId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.InvoicePlans
            .Include(x => x.Subscription)
            .FirstOrDefaultAsync(
                x => x.StripeCheckoutSessionId == sessionId,
                cancellationToken);
    }
    public async Task<IReadOnlyList<InvoicePlan>> GetMyInvoicesAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        return await _dbContext.InvoicePlans
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.IssueDate)
            .ToListAsync(cancellationToken);
    }
}