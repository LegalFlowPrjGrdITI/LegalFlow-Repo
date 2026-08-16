using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Core.Common.Behaviors;

namespace LegalFlow.Application.Common.Behaviors;

public class AiUsageBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUsageService _usageService;

    public AiUsageBehavior(
        ICurrentUserService currentUserService,
        IUsageService usageService)
    {
        _currentUserService = currentUserService;
        _usageService = usageService;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Only AI requests use this behavior.
        if (request is not IAiRequest)
        {
            return await next();
        }

        // =========================================================
        // 1. Authentication
        // =========================================================

        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        // =========================================================
        // 2. Check AI quota
        // =========================================================

        var canUseAi = await _usageService.CanUseAiAsync(userId, cancellationToken);

        if (!canUseAi)
        {
            var nextReset = DateTime.UtcNow.Date.AddDays(1);
            var message = $"لقد تجاوزت الحد اليومي لاستخدام الذكاء الاصطناعي. موعد التجديد: {nextReset:yyyy-MM-dd HH:mm} UTC";

            // إذا كان نوع الرد هو Response<T> نرجعه مباشرة
            if (typeof(TResponse).IsGenericType &&
                typeof(TResponse).GetGenericTypeDefinition() == typeof(Response<>))
            {
                var responseType = typeof(TResponse).GetGenericArguments()[0];

                // استخدام Reflection للوصول لـ BadRequest<T> المعرفة لديك
                var badRequestResult = typeof(ResponseHandler)
                    .GetMethod(nameof(ResponseHandler.BadRequest))?
                    .MakeGenericMethod(responseType)
                    .Invoke(null, new object[] { message });

                return (TResponse)badRequestResult!;
            }

            // احتياطياً في حال رمي Exception معالجة بـ Middleware
            throw new InvalidOperationException(message);
        }

        // =========================================================
        // 3. Execute AI Handler
        // =========================================================

        var response = await next();

        // =========================================================
        // 4. Record usage only after successful AI request
        // =========================================================

        if (response is IResponse result && result.Succeeded)
        {
            await _usageService.RecordAiUsageAsync(
                userId,
                cancellationToken);
        }

        return response;
    }
}