using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.ConfirmCheckout;

public class ConfirmSubscriptionCheckoutCommandHandler
    : ResponseHandler,
      IRequestHandler<ConfirmSubscriptionCheckoutCommand, Response<string>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ISubscriptionActivationService _activationService;

    public ConfirmSubscriptionCheckoutCommandHandler(
        ICurrentUserService currentUserService,
        ISubscriptionActivationService activationService,
        IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _currentUserService = currentUserService;
        _activationService = activationService;
    }

    public async Task<Response<string>> Handle(
        ConfirmSubscriptionCheckoutCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Unauthorized<string>("يجب تسجيل الدخول أولاً.");

        if (string.IsNullOrWhiteSpace(request.SessionId))
            return BadRequest<string>("رقم جلسة الدفع مطلوب.");

        var result = await _activationService.ActivateFromStripeSessionAsync(
            request.SessionId,
            _currentUserService.UserId,
            cancellationToken);

        return result.Outcome switch
        {
            ActivationOutcome.Activated or ActivationOutcome.AlreadyActivated =>
                Success(result.PlanName ?? string.Empty, message: result.Message),

            ActivationOutcome.NotPaid =>
                BadRequest<string>(result.Message),

            _ =>
                NotFound<string>(result.Message)
        };
    }
}
