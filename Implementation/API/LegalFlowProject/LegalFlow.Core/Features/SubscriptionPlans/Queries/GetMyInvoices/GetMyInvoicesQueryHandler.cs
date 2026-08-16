using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMyInvoices;

public class GetMyInvoicesQueryHandler
    : ResponseHandler,
      IRequestHandler<
          GetMyInvoicesQuery,
          Response<IReadOnlyList<InvoiceDto>>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public GetMyInvoicesQueryHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<IReadOnlyList<InvoiceDto>>> Handle(
        GetMyInvoicesQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<IReadOnlyList<InvoiceDto>>(
                "يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        var invoices =
            await _repositoryManager.InvoiceRepository
                .GetMyInvoicesAsync(
                    userId,
                    cancellationToken);

        var result = invoices
            .Select(invoice => new InvoiceDto(
                invoice.Id,
                invoice.InvoiceNumber,
                invoice.SubscriptionId,
                invoice.Amount,
                invoice.TaxAmount,
                invoice.TotalAmount,
                invoice.Currency,
                invoice.Status.ToString(),
                invoice.IssueDate,
                invoice.PaidAt,
                invoice.StripePaymentIntentId,
                invoice.StripeCheckoutSessionId,
                invoice.ReceiptUrl))
            .ToList();

        return Success<IReadOnlyList<InvoiceDto>>(result);
    }
}