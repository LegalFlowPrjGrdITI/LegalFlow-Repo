namespace LegalFlow.Application.Features.Subscriptions.Commands.ConfirmCheckout;

/// <summary>
/// بينداها الفرونت أول ما المستخدم يرجع من صفحة Stripe.
/// السيرفر بيسأل Stripe عن حالة الجلسة ويفعّل الاشتراك لو الدفع تم.
/// </summary>
public record ConfirmSubscriptionCheckoutCommand(
    string SessionId
) : IRequest<Response<string>>;
