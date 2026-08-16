using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.DeactivateSubscriptionPlan;

public class DeactivateSubscriptionPlanCommandHandler
    : ResponseHandler,
      IRequestHandler<
          DeactivateSubscriptionPlanCommand,
          Response<SubscriptionPlanDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public DeactivateSubscriptionPlanCommandHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SubscriptionPlanDto>> Handle(
        DeactivateSubscriptionPlanCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Authentication
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<SubscriptionPlanDto>(
                "يجب تسجيل الدخول أولاً.");
        }

        // 2. Admin authorization
        if (!_currentUserService.IsInRole("Admin"))
        {
            return Unauthorized<SubscriptionPlanDto>(
                "ليس لديك صلاحية لإدارة خطط الاشتراك.");
        }

        // 3. Get plan for update
        var plan =
            await _repositoryManager.SubscriptionRepository
                .GetPlanForUpdateAsync(
                    request.PlanId,
                    cancellationToken);

        if (plan is null)
        {
            return NotFound<SubscriptionPlanDto>(
                "خطة الاشتراك غير موجودة.");
        }

        // 4. Already inactive
        if (!plan.IsActive)
        {
            return BadRequest<SubscriptionPlanDto>(
                "خطة الاشتراك غير مفعّلة بالفعل.");
        }

        // 5. Deactivate plan
        plan.IsActive = false;

        // 6. Save
        await _repositoryManager.SaveChangesAsync();

        // 7. Response
        var response = new SubscriptionPlanDto(
            plan.Id,
            plan.Name,
            plan.Price,
            plan.DailyAiQuota,
            plan.MaxFileSizeInBytes,
            plan.StorageLimitInBytes,
            plan.IsActive,
            plan.IsLawyer);

        return Success(response);
    }
}