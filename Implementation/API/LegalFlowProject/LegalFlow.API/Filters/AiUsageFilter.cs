using LegalFlow.Application.IServices.Usage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LegalFlow.Api.Filters;

public class AiUsageFilter : IAsyncActionFilter
{
    private readonly IUsageService _usageService;

    public AiUsageFilter(IUsageService usageService)
    {
        _usageService = usageService;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        // 1. الحصول على UserId من الـ JWT
        var userIdClaim =
            context.HttpContext.User.FindFirst("Id")?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            context.Result = new UnauthorizedObjectResult(
                new
                {
                    Success = false,
                    Message = "يجب تسجيل الدخول أولاً."
                });

            return;
        }

        // 2. التأكد أن المستخدم يستطيع استخدام AI
        var canUseAi =
            await _usageService.CanUseAiAsync(
                userId,
                context.HttpContext.RequestAborted);

        if (!canUseAi)
        {
            context.Result = new ObjectResult(
                new
                {
                    Success = false,
                    Message =
                        "لقد انتهت حصتك اليومية من استخدام الذكاء الاصطناعي. يرجى الترقية إلى خطة أعلى أو المحاولة مرة أخرى غدًا."
                })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };

            return;
        }

        var executedContext = await next();

        if (executedContext.Exception is null &&
            context.HttpContext.Response.StatusCode is >= 200 and < 300)
        {
            await _usageService.RecordAiUsageAsync(
                userId,
                context.HttpContext.RequestAborted);
        }
    }
}