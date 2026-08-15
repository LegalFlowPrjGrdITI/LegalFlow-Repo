using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Application.Features.Subscriptions.Commands.UpdateSubscriptionPlan;

public class UpdateSubscriptionPlanCommandHandler
    : ResponseHandler,
      IRequestHandler<
          UpdateSubscriptionPlanCommand,
          Response<SubscriptionPlanDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public UpdateSubscriptionPlanCommandHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SubscriptionPlanDto>> Handle(
        UpdateSubscriptionPlanCommand request,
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

        // 3. Validation
        var planName = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(planName))
        {
            return BadRequest<SubscriptionPlanDto>(
                "اسم خطة الاشتراك مطلوب.");
        }

        if (request.Price < 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "سعر خطة الاشتراك لا يمكن أن يكون سالبًا.");
        }

        if (request.DailyAiQuota < 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "حد استخدام الذكاء الاصطناعي لا يمكن أن يكون سالبًا.");
        }

        if (request.MaxFileSizeInBytes <= 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "الحد الأقصى لحجم الملف يجب أن يكون أكبر من صفر.");
        }

        if (request.StorageLimitInBytes <= 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "الحد الأقصى للمساحة التخزينية يجب أن يكون أكبر من صفر.");
        }

        if (request.MaxFileSizeInBytes >
            request.StorageLimitInBytes)
        {
            return BadRequest<SubscriptionPlanDto>(
                "حجم الملف الواحد لا يمكن أن يكون أكبر من المساحة التخزينية للخطة.");
        }

        // 4. Get existing plan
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

        // 5. Check if the plan type is being changed
        if (plan.IsLawyer != request.IsLawyer)
        {
            var hasSubscriptions =
                await _repositoryManager.SubscriptionRepository
                    .HasSubscriptionsAsync(
                        plan.Id,
                        cancellationToken);

            if (hasSubscriptions)
            {
                return BadRequest<SubscriptionPlanDto>(
                    "لا يمكن تغيير نوع الخطة لأن هناك مستخدمين مشتركين بها بالفعل.");
            }
        }

        // 6. Check duplicate name
        var nameExists =
            await _repositoryManager.SubscriptionRepository
                .PlanNameExistsExceptSelfAsync(
                    plan.Id,
                    planName,
                    request.IsLawyer,
                    cancellationToken);

        // لو الاسم موجود، نتأكد أنه مش نفس الخطة الحالية
        if (nameExists &&
            !string.Equals(
                plan.Name,
                planName,
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest<SubscriptionPlanDto>(
                "توجد خطة اشتراك أخرى بهذا الاسم لنفس نوع المستخدم.");
        }

        // 7. Update entity
        plan.Name = planName;
        plan.Price = request.Price;
        plan.DailyAiQuota = request.DailyAiQuota;
        plan.MaxFileSizeInBytes = request.MaxFileSizeInBytes;
        plan.StorageLimitInBytes = request.StorageLimitInBytes;
        plan.IsLawyer = request.IsLawyer;
        plan.IsActive = request.IsActive;

        // 8. Save
        await _repositoryManager.SaveChangesAsync();

        // 9. Mapping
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