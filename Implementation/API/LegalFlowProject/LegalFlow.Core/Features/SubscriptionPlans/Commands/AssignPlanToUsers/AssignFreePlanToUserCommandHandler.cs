using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Application.IServices.Subscriptions;
using LegalFlow.Entities.Enums.Users;

namespace LegalFlow.Application.Features.Subscriptions.Commands.AssignPlanToUser;

public class AssignFreePlanToUserCommandHandler
    : ResponseHandler,
      IRequestHandler<
          AssignFreePlanToUserCommand,
          Response<UserSubscriptionDto>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ISubscriptionService _subscriptionService;

    public AssignFreePlanToUserCommandHandler(
        ICurrentUserService currentUserService,
        ISubscriptionService subscriptionService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _currentUserService = currentUserService;
        _subscriptionService = subscriptionService;
    }

    public async Task<Response<UserSubscriptionDto>> Handle(
        AssignFreePlanToUserCommand request,
        CancellationToken cancellationToken)
    {
        // 1. التأكد من تسجيل الدخول
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<UserSubscriptionDto>(
                "يجب تسجيل الدخول أولاً.");
        }

        // 2. تحديد المستخدم الحالي من الـ JWT
        var userId = _currentUserService.UserId;

        // 3. تحديد نوع المستخدم من الـ JWT
        var role = _currentUserService.Role;

        if (string.IsNullOrWhiteSpace(role))
        {
            return BadRequest<UserSubscriptionDto>(
                "لا يمكن تحديد نوع المستخدم.");
        }

        if (!Enum.TryParse<UserRole>(
                role,
                true,
                out var userRole))
        {
            return BadRequest<UserSubscriptionDto>(
                "نوع المستخدم غير صالح.");
        }

        // 4. تحديد هل المستخدم Lawyer أم Client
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
                return BadRequest<UserSubscriptionDto>(
                    "هذا النوع من المستخدمين لا يمكنه امتلاك اشتراك.");
        }

        try
        {
            await _subscriptionService.AssignPlanToUserAsync(
                userId,
                request.PlanId,
                isLawyer,
                cancellationToken);

            var subscription =
                await _subscriptionService
                    .GetUserActiveSubscriptionAsync(
                        userId,
                        cancellationToken);

            if (subscription is null)
            {
                return BadRequest<UserSubscriptionDto>(
                    "تعذر إنشاء الاشتراك.");
            }

            return Success(subscription);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest<UserSubscriptionDto>(
                ex.Message);
        }
    }
}