using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Usage;

namespace LegalFlow.Application.Common.Behaviors;

public interface IDocumentAnalysisRequest { }
public class DocumentAnalysisBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUsageService _usageService;

    public DocumentAnalysisBehavior(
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
        if (request is not IDocumentAnalysisRequest)
        {
            return await next();
        }

        // 1. Authentication
        if (!_currentUserService.IsAuthenticated)
        {
            return CreateBadRequestResponse("يجب تسجيل الدخول أولاً.");
        }

        var userId = _currentUserService.UserId;

        // 2. Check Document Analysis Quota
        var canAnalyze = await _usageService.CanAnalyzeDocumentAsync(userId, cancellationToken);
        if (!canAnalyze)
        {
            return CreateBadRequestResponse("لقد انتهت الكوتة اليومية لتحليل المستندات.");
        }

        // 3. Continue to OCR Handler
        var response = await next();

        // 4. Record Usage only on success
        if (response is IResponse result && result.Succeeded)
        {
            await _usageService.RecordDocumentAnalysisAsync(userId, cancellationToken);
        }

        return response;
    }

    // Helper: Dynamic Response Creation for Frontend
    private TResponse CreateBadRequestResponse(string message)
    {
        if (typeof(TResponse).IsGenericType &&
            typeof(TResponse).GetGenericTypeDefinition() == typeof(Response<>))
        {
            var dataType = typeof(TResponse).GetGenericArguments()[0];

            // 1. Trying static method first
            var staticMethod = typeof(ResponseHandler).GetMethod(nameof(ResponseHandler.BadRequest));
            if (staticMethod != null && staticMethod.IsStatic)
            {
                var genericMethod = staticMethod.MakeGenericMethod(dataType);
                return (TResponse)genericMethod.Invoke(null, new object[] { message })!;
            }

            // 2. Fallback to Instance Method
            var handlerInstance = Activator.CreateInstance<ResponseHandler>();
            var instanceMethod = typeof(ResponseHandler).GetMethod(nameof(ResponseHandler.BadRequest));
            if (instanceMethod != null)
            {
                var genericMethod = instanceMethod.MakeGenericMethod(dataType);
                return (TResponse)genericMethod.Invoke(handlerInstance, new object[] { message })!;
            }
        }

        throw new InvalidOperationException(message);
    }
}