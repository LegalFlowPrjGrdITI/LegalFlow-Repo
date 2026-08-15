using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.ActivateSubscriptionPlan;

public class ActivateSubscriptionPlanCommandHandler
    : ResponseHandler,
      IRequestHandler<
          ActivateSubscriptionPlanCommand,
          Response<SubscriptionPlanDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public ActivateSubscriptionPlanCommandHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SubscriptionPlanDto>> Handle(
        ActivateSubscriptionPlanCommand request,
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

        // 4. Already active
        if (plan.IsActive)
        {
            return BadRequest<SubscriptionPlanDto>(
                "خطة الاشتراك مفعّلة بالفعل.");
        }

        // 5. Make sure another plan doesn't
        // already have the same name and user type
        var duplicateExists =
            await _repositoryManager.SubscriptionRepository
                .PlanNameExistsExceptSelfAsync(
                    plan.Id,
                    plan.Name,
                    plan.IsLawyer,
                    cancellationToken);

        if (duplicateExists)
        {
            return BadRequest<SubscriptionPlanDto>(
                "لا يمكن تفعيل الخطة لأن هناك خطة أخرى بنفس الاسم لنفس نوع المستخدم.");
        }

        // 6. Activate
        plan.IsActive = true;

        // 7. Save
        await _repositoryManager.SaveChangesAsync();

        // 8. Response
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