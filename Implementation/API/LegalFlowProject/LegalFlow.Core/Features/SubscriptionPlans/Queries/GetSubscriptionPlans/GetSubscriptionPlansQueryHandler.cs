using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Subscriptions;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Application.Features.Subscriptions.Queries.GetPlans;

public class GetSubscriptionPlansQueryHandler
    : ResponseHandler,
      IRequestHandler<
          GetSubscriptionPlansQuery,
          Response<IReadOnlyList<SubscriptionPlanDto>>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ISubscriptionService _subscriptionService;

    public GetSubscriptionPlansQueryHandler(
        ICurrentUserService currentUserService,
        ISubscriptionService subscriptionService,IStringLocalizer<SharedResources> stringLocalizer):base(stringLocalizer)
    {
        _currentUserService = currentUserService;
        _subscriptionService = subscriptionService;
    }

    public async Task<Response<IReadOnlyList<SubscriptionPlanDto>>> Handle(
        GetSubscriptionPlansQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<IReadOnlyList<SubscriptionPlanDto>>(
                "يجب تسجيل الدخول أولاً.");
        }

        var role = _currentUserService.Role;

        if (string.IsNullOrWhiteSpace(role))
        {
            return BadRequest<IReadOnlyList<SubscriptionPlanDto>>(
                "لا يمكن تحديد نوع المستخدم.");
        }

        if (!Enum.TryParse<UserRole>(
                role,
                true,
                out var userRole))
        {
            return BadRequest<IReadOnlyList<SubscriptionPlanDto>>(
                "نوع المستخدم غير صالح.");
        }

        bool isLawyer;

        switch (userRole)
        {
            case UserRole.Lawyer:
                isLawyer = true;
                break;

            case UserRole.Client:
                isLawyer = false;
                break;

            default:
                return BadRequest<IReadOnlyList<SubscriptionPlanDto>>(
                    "هذا النوع من المستخدمين لا يملك خطط اشتراك.");
        }

        var plans =
            await _subscriptionService.GetPlansForUserTypeAsync(
                isLawyer,
                cancellationToken);

        return Success(plans);
    }
}