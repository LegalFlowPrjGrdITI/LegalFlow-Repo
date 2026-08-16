using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetMyInvoices;

public record GetMyInvoicesQuery
    : IRequest<Response<IReadOnlyList<InvoiceDto>>>;