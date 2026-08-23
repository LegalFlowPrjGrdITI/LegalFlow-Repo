using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionCheckout;

public class CreateSubscriptionCheckoutCommandHandler
    : ResponseHandler,
      IRequestHandler<
          CreateSubscriptionCheckoutCommand,
          Response<SubscriptionCheckoutDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IStripeService _stripeService;
    private readonly StripeSettings _stripeSettings;

    public CreateSubscriptionCheckoutCommandHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService,
        IStripeService stripeService,
        IOptions<StripeSettings> stripeSettings,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
        _stripeService = stripeService;
        _stripeSettings = stripeSettings.Value;
    }

    public async Task<Response<SubscriptionCheckoutDto>> Handle(
        CreateSubscriptionCheckoutCommand request,
        CancellationToken cancellationToken)
    {
        // =========================================================
        // 1. Authentication
        // =========================================================

        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<SubscriptionCheckoutDto>(
                "يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        // =========================================================
        // 2. Get user role
        // =========================================================

        var role = _currentUserService.Role;

        if (string.IsNullOrWhiteSpace(role))
        {
            return BadRequest<SubscriptionCheckoutDto>(
                "لا يمكن تحديد نوع المستخدم.");
        }

        if (!Enum.TryParse<UserRole>(
                role,
                true,
                out var userRole))
        {
            return BadRequest<SubscriptionCheckoutDto>(
                "نوع المستخدم غير صالح.");
        }

        bool isLawyer;

        switch (userRole)
        {
            case UserRole.Lawyer:
                isLawyer = true;
                break;

            case UserRole.TempClient:
            case UserRole.Client:
                isLawyer = false;
                break;

            default:
                return BadRequest<SubscriptionCheckoutDto>(
                    "هذا النوع من المستخدمين لا يمكنه الاشتراك.");
        }

        // =========================================================
        // 3. Get selected subscription plan
        // =========================================================

        var plan =
            await _repositoryManager.SubscriptionRepository
                .GetPlanForAssignmentAsync(
                    request.PlanId,
                    cancellationToken);

        if (plan is null)
        {
            return NotFound<SubscriptionCheckoutDto>(
                "خطة الاشتراك غير موجودة.");
        }

        // =========================================================
        // 4. Plan must be active
        // =========================================================

        if (!plan.IsActive)
        {
            return BadRequest<SubscriptionCheckoutDto>(
                "خطة الاشتراك غير مفعّلة حالياً.");
        }

        // =========================================================
        // 5. Check plan user type
        // =========================================================

        if (plan.IsLawyer != isLawyer)
        {
            return BadRequest<SubscriptionCheckoutDto>(
                "خطة الاشتراك غير متاحة لنوع المستخدم الحالي.");
        }

        // =========================================================
        // 6. This endpoint is only for paid plans
        // =========================================================

        if (plan.Price <= 0)
        {
            return BadRequest<SubscriptionCheckoutDto>(
                "هذه الخطة مجانية ويمكن تفعيلها مباشرة.");
        }

        // =========================================================
        // 7. Create Pending Invoice
        // =========================================================

        var invoice = new InvoicePlan
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            // Subscription will be created only after
            // successful payment through Stripe webhook.
            SubscriptionId = null,

            InvoiceNumber = GenerateInvoiceNumber(),

            Amount = plan.Price,

            TaxAmount = 0,

            TotalAmount = plan.Price,

            Currency = _stripeSettings.Currency,

            Status = InvoiceStatus.Pending,

            IssueDate = DateTime.UtcNow
        };

        await _repositoryManager.InvoiceRepository
            .AddAsync(
                invoice,
                cancellationToken);

        await _repositoryManager.SaveChangesAsync();

        // =========================================================
        // 8. Create Stripe Checkout Session
        // =========================================================

        var checkout =
            await _stripeService.CreateCheckoutSessionAsync(
                invoice.Id,
                plan.Id,
                plan.Name,
                invoice.TotalAmount,
                invoice.Currency,
                cancellationToken);

        // =========================================================
        // 9. Store Stripe Checkout Session ID
        // =========================================================

        invoice.StripeCheckoutSessionId =
            checkout.SessionId;

        await _repositoryManager.SaveChangesAsync();

        // =========================================================
        // 10. Return Checkout information
        // =========================================================

        var response = new SubscriptionCheckoutDto(
            invoice.Id,
            plan.Id,
            plan.Name,
            invoice.TotalAmount,
            invoice.Currency,
            invoice.Status.ToString(),
            checkout.CheckoutUrl);

        return Success(response);
    }

    // =========================================================
    // Generate unique invoice number
    // =========================================================

    private static string GenerateInvoiceNumber()
    {
        return
            $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-" +
            $"{Guid.NewGuid():N}"[..8].ToUpperInvariant();
    }
}