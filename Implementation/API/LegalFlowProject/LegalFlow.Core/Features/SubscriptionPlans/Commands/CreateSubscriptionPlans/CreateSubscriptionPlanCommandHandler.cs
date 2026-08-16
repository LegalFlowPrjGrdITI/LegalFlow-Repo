using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.DTOs.Subscriptions;
using LegalFlow.Entities.Models.SubscriptionPlans;

namespace LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionPlan;

public class CreateSubscriptionPlanCommandHandler
    : ResponseHandler,
      IRequestHandler<
          CreateSubscriptionPlanCommand,
          Response<SubscriptionPlanDto>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly ICurrentUserService _currentUserService;

    public CreateSubscriptionPlanCommandHandler(
        IRepositoryManager repositoryManager,
        ICurrentUserService currentUserService, IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _repositoryManager = repositoryManager;
        _currentUserService = currentUserService;
    }

    public async Task<Response<SubscriptionPlanDto>> Handle(
        CreateSubscriptionPlanCommand request,
        CancellationToken cancellationToken)
    {
        // 1. التأكد من تسجيل الدخول
        if (!_currentUserService.IsAuthenticated)
        {
            return Unauthorized<SubscriptionPlanDto>(
                "يجب تسجيل الدخول أولاً.");
        }

        // 2. التأكد أن المستخدم Admin
        if (!_currentUserService.IsInRole("Admin"))
        {
            return Unauthorized<SubscriptionPlanDto>(
                "ليس لديك صلاحية لإدارة خطط الاشتراك.");
        }

        // 3. تنظيف اسم الخطة
        var planName = request.Name?.Trim();

        if (string.IsNullOrWhiteSpace(planName))
        {
            return BadRequest<SubscriptionPlanDto>(
                "اسم خطة الاشتراك مطلوب.");
        }

        // 4. التحقق من السعر
        if (request.Price < 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "سعر خطة الاشتراك لا يمكن أن يكون سالبًا.");
        }

        // 5. التحقق من AI Quota
        if (request.DailyAiQuota < 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "حد استخدام الذكاء الاصطناعي لا يمكن أن يكون سالبًا.");
        }

        // 6. التحقق من حجم الملف
        if (request.MaxFileSizeInBytes <= 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "الحد الأقصى لحجم الملف يجب أن يكون أكبر من صفر.");
        }

        // 7. التحقق من مساحة التخزين
        if (request.StorageLimitInBytes <= 0)
        {
            return BadRequest<SubscriptionPlanDto>(
                "الحد الأقصى للمساحة التخزينية يجب أن يكون أكبر من صفر.");
        }

        // 8. الملف الواحد لا يمكن أن يكون أكبر من Storage Limit
        if (request.MaxFileSizeInBytes >
            request.StorageLimitInBytes)
        {
            return BadRequest<SubscriptionPlanDto>(
                "حجم الملف الواحد لا يمكن أن يكون أكبر من المساحة التخزينية للخطة.");
        }

        // 9. التأكد من عدم وجود خطة بنفس الاسم
        // لنفس نوع المستخدم
        var planNameExists =
            await _repositoryManager.SubscriptionRepository
                .PlanNameExistsExceptSelfAsync(
                    Guid.Empty,
                    planName,
                    request.IsLawyer,
                    cancellationToken);

        if (planNameExists)
        {
            return BadRequest<SubscriptionPlanDto>(
                "توجد خطة اشتراك بهذا الاسم بالفعل لهذا النوع من المستخدمين.");
        }

        // 10. إنشاء الخطة
        var plan = new SubscriptionPlan
        {
            Id = Guid.NewGuid(),

            Name = planName,

            Price = request.Price,

            DailyAiQuota =
                request.DailyAiQuota,

            MaxFileSizeInBytes =
                request.MaxFileSizeInBytes,

            StorageLimitInBytes =
                request.StorageLimitInBytes,

            IsActive = true,

            IsLawyer =
                request.IsLawyer,

            CreatedByAdminId =
                _currentUserService.UserId
        };

        // 11. إضافة الخطة
        await _repositoryManager.SubscriptionRepository
            .AddPlanAsync(
                plan,
                cancellationToken);

        // 12. حفظ التغييرات
        await _repositoryManager.SaveChangesAsync();

        // 13. Mapping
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