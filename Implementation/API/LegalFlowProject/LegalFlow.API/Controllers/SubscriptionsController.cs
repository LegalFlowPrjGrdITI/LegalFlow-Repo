using LegalFlow.Application.Features.Subscriptions.Commands.ActivateSubscriptionPlan;
using LegalFlow.Application.Features.Subscriptions.Commands.AssignPlanToUser;
using LegalFlow.Application.Features.Subscriptions.Commands.ConfirmCheckout;
using LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionCheckout;
using LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionPlan;
using LegalFlow.Application.Features.Subscriptions.Commands.DeactivateSubscriptionPlan;
using LegalFlow.Application.Features.Subscriptions.Commands.UpdateSubscriptionPlan;
using LegalFlow.Application.Features.Subscriptions.Queries.GetMyActiveSubscription;
using LegalFlow.Application.Features.Subscriptions.Queries.GetMyInvoices;
using LegalFlow.Application.Features.Subscriptions.Queries.GetMySubscriptionDetails;
using LegalFlow.Application.Features.Subscriptions.Queries.GetPlans;
using Stripe;

namespace LegalFlow.Api.Controllers;


public class SubscriptionController : AppControllerBase
{

    // =========================================================
    // USER
    // =========================================================

    /// <summary>
    /// Get active subscription plans for the current user's type.
    /// </summary>
    [HttpGet(Routing.SubscriptionRouting.GetPlans)]
    public async Task<IActionResult> GetPlans(
        CancellationToken cancellationToken)
    {
        // الـ Handler نفسه يحدد نوع المستخدم من الـ JWT
        var query = new GetSubscriptionPlansQuery();

        var response = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Get current user's active subscription.
    /// </summary>
    [HttpGet(Routing.SubscriptionRouting.GetUserSubscription)]
    public async Task<IActionResult> GetMySubscription(
        CancellationToken cancellationToken)
    {
        var query = new GetMyActiveSubscriptionQuery();

        var response = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Get current user's subscription and usage details.
    /// </summary>
    [HttpGet(Routing.SubscriptionRouting.GetMySubscriptionDetails)]
    public async Task<IActionResult> GetMySubscriptionDetails(
        CancellationToken cancellationToken)
    {
        var query = new GetMySubscriptionDetailsQuery();

        var response = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Assign a Free plan to the current user.
    /// Paid plans must go through payment first.
    /// </summary>
    [HttpPost(Routing.SubscriptionRouting.AssignFreePlan)]
    public async Task<IActionResult> AssignFreePlan(
        [FromBody] AssignFreePlanToUserCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    // =========================================================
    // ADMIN
    // =========================================================

    /// <summary>
    /// Create a new subscription plan.
    /// </summary>
    [HttpPost(Routing.SubscriptionRouting.CreatePlan)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreatePlan(
        [FromBody] CreateSubscriptionPlanCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Update an existing subscription plan.
    /// </summary>
    [HttpPut(Routing.SubscriptionRouting.UpdatePlan)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePlan(
        Guid planId,
        [FromBody] UpdateSubscriptionPlanCommand command,
        CancellationToken cancellationToken)
    {
        // منع اختلاف الـ route id عن الـ command id
        if (planId != command.PlanId)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "معرف الخطة في الرابط لا يتطابق مع معرف الخطة في الطلب."
            });
        }

        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Activate a subscription plan.
    /// </summary>
    [HttpPatch(Routing.SubscriptionRouting.ActivatePlan)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivatePlan(
        Guid planId,
        CancellationToken cancellationToken)
    {
        var command =
            new ActivateSubscriptionPlanCommand(planId);

        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Deactivate a subscription plan.
    /// </summary>
    [HttpPatch(Routing.SubscriptionRouting.DeactivatePlan)]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivatePlan(
        Guid planId,
        CancellationToken cancellationToken)
    {
        var command =
            new DeactivateSubscriptionPlanCommand(planId);

        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }
    /// <summary>
    /// Create a Stripe Checkout Session for a paid subscription plan.
    /// </summary>
    [HttpPost(Routing.SubscriptionRouting.CreateCheckout)]
    public async Task<IActionResult> CreateCheckout(
        [FromBody] CreateSubscriptionCheckoutCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// بينداها الفرونت أول ما المستخدم يرجع من صفحة الدفع.
    /// السيرفر بيسأل Stripe عن حالة الجلسة ويفعّل الاشتراك لو الدفع تم —
    /// كده مش معتمدين على الـ webhook اللي مبيوصلش للـ localhost.
    /// </summary>
    [HttpPost(Routing.SubscriptionRouting.ConfirmCheckout)]
    public async Task<IActionResult> ConfirmCheckout(
        [FromBody] ConfirmSubscriptionCheckoutCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            command,
            cancellationToken);

        return NewResult(response);
    }

    [AllowAnonymous]
    [HttpPost(Routing.SubscriptionRouting.StripeWebhook)]
    public async Task<IActionResult> StripeWebhook(
    CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);

        var json = await reader.ReadToEndAsync(
            cancellationToken);

        var signature =
            Request.Headers["Stripe-Signature"]
                .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(signature))
        {
            return BadRequest(
                "Stripe-Signature header is missing.");
        }

        try
        {
            await _stripeWebhookService.HandleWebhookAsync(
                json,
                signature,
                cancellationToken);

            return Ok();
        }
        catch (StripeException)
        {
            return BadRequest();
        }
        catch (Exception)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError);
        }

    }
    [HttpGet(Routing.SubscriptionRouting.GetMyInvoices)]
    public async Task<IActionResult> GetMyInvoices(
    CancellationToken cancellationToken)
    {
        var query = new GetMyInvoicesQuery();

        var response = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(response);
    }
}