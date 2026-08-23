using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Subscriptions;
using LegalFlow.Entities.Enums.Invoices;
using LegalFlow.Entities.Models.SubscriptionPlans;
using Microsoft.Extensions.Logging;
using InvoiceStatus = LegalFlow.Entities.Models.SubscriptionPlans.InvoiceStatus;

namespace LegalFlow.Application.Services.Subscriptions;

public class SubscriptionActivationService : ISubscriptionActivationService
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IStripeService _stripeService;
    private readonly ILogger<SubscriptionActivationService> _logger;

    public SubscriptionActivationService(
        IRepositoryManager repositoryManager,
        IStripeService stripeService,
        ILogger<SubscriptionActivationService> logger)
    {
        _repositoryManager = repositoryManager;
        _stripeService = stripeService;
        _logger = logger;
    }

    public async Task<ActivationResult> ActivateFromStripeSessionAsync(
        string sessionId,
        Guid? expectedUserId,
        CancellationToken cancellationToken = default)
    {
        // 1. نسأل Stripe نفسه — مش بنثق في أي حاجة جاية من المتصفح
        var session = await _stripeService.GetSessionStatusAsync(sessionId, cancellationToken);

        if (session is null)
        {
            return new ActivationResult(
                ActivationOutcome.NotFound,
                Message: "جلسة الدفع غير موجودة.");
        }

        if (!session.IsPaid)
        {
            return new ActivationResult(
                ActivationOutcome.NotPaid,
                Message: "لم يتم استلام الدفع بعد.");
        }

        // 2. الفاتورة المرتبطة بالجلسة
        var invoice = await _repositoryManager.InvoiceRepository
            .GetByStripeCheckoutSessionIdAsync(sessionId, cancellationToken);

        if (invoice is null)
        {
            _logger.LogWarning("جلسة Stripe {SessionId} مدفوعة لكن مفيش فاتورة مرتبطة بيها.", sessionId);

            return new ActivationResult(
                ActivationOutcome.NotFound,
                Message: "الفاتورة غير موجودة.");
        }

        // 3. لو الطلب جاي من المتصفح، نتأكد إن الفاتورة بتاعت نفس المستخدم
        if (expectedUserId.HasValue && invoice.UserId != expectedUserId.Value)
        {
            return new ActivationResult(
                ActivationOutcome.NotFound,
                Message: "الفاتورة غير موجودة.");
        }

        // 4. idempotency — الـ webhook والرجوع من Stripe ممكن يوصلوا الاتنين
        if (invoice.Status == InvoiceStatus.Paid)
        {
            var current = await _repositoryManager.SubscriptionRepository
                .GetActiveSubscriptionAsync(invoice.UserId, cancellationToken);

            return new ActivationResult(
                ActivationOutcome.AlreadyActivated,
                PlanName: current?.Plan?.Name,
                Message: "تم تفعيل هذا الاشتراك بالفعل.");
        }

        // 5. الخطة — من metadata الجلسة
        if (session.PlanId is null)
        {
            _logger.LogError("جلسة Stripe {SessionId} من غير PlanId في الـ metadata.", sessionId);

            return new ActivationResult(
                ActivationOutcome.NotFound,
                Message: "تعذر تحديد خطة الاشتراك.");
        }

        var plan = await _repositoryManager.SubscriptionRepository
            .GetPlanForAssignmentAsync(session.PlanId.Value, cancellationToken);

        if (plan is null)
        {
            return new ActivationResult(
                ActivationOutcome.NotFound,
                Message: "خطة الاشتراك غير موجودة.");
        }

        // 6. تحديث الفاتورة + تبديل الاشتراك في transaction واحدة
        await using var transaction =
            await _repositoryManager.BeginTransactionAsync();

        try
        {
            invoice.Status = InvoiceStatus.Paid;
            invoice.PaidAt = DateTime.UtcNow;
            invoice.StripePaymentIntentId = session.PaymentIntentId;
            invoice.StripeCustomerId = session.CustomerId;

            await _repositoryManager.SubscriptionRepository
                .DeactivateCurrentSubscriptionAsync(invoice.UserId, cancellationToken);

            var subscription = new UserSubscription
            {
                Id = Guid.NewGuid(),
                UserId = invoice.UserId,
                PlanId = plan.Id,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1),
                IsActive = true,
                AutoRenew = false
            };

            await _repositoryManager.SubscriptionRepository
                .AddSubscriptionAsync(subscription, cancellationToken);

            invoice.SubscriptionId = subscription.Id;

            await _repositoryManager.SaveChangesAsync();
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation(
                "تم تفعيل اشتراك {PlanName} للمستخدم {UserId} من جلسة {SessionId}.",
                plan.Name, invoice.UserId, sessionId);

            return new ActivationResult(
                ActivationOutcome.Activated,
                PlanName: plan.Name,
                Message: "تم تفعيل اشتراكك بنجاح.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);

            _logger.LogError(ex, "فشل تفعيل الاشتراك من جلسة {SessionId}.", sessionId);
            throw;
        }
    }
}
