using LegalFlow.Application.IServices.Subscriptions;
using Microsoft.Extensions.Logging;
using Stripe;
using Stripe.Checkout;
using StripeSession = global::Stripe.Checkout.Session;

namespace LegalFlow.Infrastructure.Services.Stripe;

/// <summary>
/// الـ webhook هو الضمانة في الإنتاج لو المستخدم قفل المتصفح قبل ما يرجع.
/// على localhost مش هيوصل — عشان كده صفحة الرجوع بتأكد الدفع بنفسها كمان،
/// والاتنين بينادوا نفس خدمة التفعيل (idempotent).
/// </summary>
public class StripeWebhookService : IStripeWebhookService
{
    private readonly StripeSettings _settings;
    private readonly ISubscriptionActivationService _activationService;
    private readonly ILogger<StripeWebhookService> _logger;

    public StripeWebhookService(
        IOptions<StripeSettings> options,
        ISubscriptionActivationService activationService,
        ILogger<StripeWebhookService> logger)
    {
        _settings = options.Value;
        _activationService = activationService;
        _logger = logger;
    }

    public async Task HandleWebhookAsync(
        string json,
        string signature,
        CancellationToken cancellationToken = default)
    {
        // التحقق من التوقيع — بيمنع أي حد يبعت أحداث مزيفة
        var stripeEvent = EventUtility.ConstructEvent(
            json,
            signature,
            _settings.WebhookSecret);

        if (stripeEvent.Type is not ("checkout.session.completed" or "checkout.session.async_payment_succeeded"))
        {
            _logger.LogInformation("تم تجاهل حدث Stripe من نوع {EventType}.", stripeEvent.Type);
            return;
        }

        if (stripeEvent.Data.Object is not StripeSession session)
        {
            _logger.LogWarning("حدث {EventType} من غير Session صالحة.", stripeEvent.Type);
            return;
        }

        // expectedUserId = null لأن الطلب جاي من Stripe مش من متصفح مستخدم
        var result = await _activationService.ActivateFromStripeSessionAsync(
            session.Id,
            expectedUserId: null,
            cancellationToken);

        _logger.LogInformation(
            "معالجة webhook للجلسة {SessionId} انتهت بالنتيجة {Outcome}.",
            session.Id,
            result.Outcome);
    }
}
