using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Core.Common.Behaviors;

namespace LegalFlow.Application.Common.Behaviors;

public class FileUploadBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUsageService _usageService;

    public FileUploadBehavior(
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
        // =========================================================
        // 1. Single File Validation
        // =========================================================
        if (request is IFileUploadRequest singleFileRequest)
        {
            var errorMessage = await ValidateSingleFileAsync(singleFileRequest, cancellationToken);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                return CreateBadRequestResponse(errorMessage);
            }
        }

        // =========================================================
        // 2. Multiple Files Validation
        // =========================================================
        if (request is IMultipleFileUploadRequest multipleFileRequest)
        {
            var errorMessage = await ValidateMultipleFilesAsync(multipleFileRequest, cancellationToken);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                return CreateBadRequestResponse(errorMessage);
            }
        }

        return await next();
    }

    // =============================================================
    // SINGLE FILE VALIDATION
    // =============================================================
    private async Task<string?> ValidateSingleFileAsync(
        IFileUploadRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return "يجب تسجيل الدخول أولاً.";
        }

        var userId = _currentUserService.UserId;

        var result = await _usageService.CanUploadFileAsync(
            userId,
            request.FileSizeInBytes,
            cancellationToken);

        if (!result.CanUpload)
        {
            return result.Message ?? "لا يمكن رفع الملف لأنك تجاوزت الحد المسموح في خطتك.";
        }

        return null; // لا يوجد خطأ
    }

    // =============================================================
    // MULTIPLE FILES VALIDATION
    // =============================================================
    private async Task<string?> ValidateMultipleFilesAsync(
        IMultipleFileUploadRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return "يجب تسجيل الدخول أولاً.";
        }

        if (request.FileSizesInBytes is null || request.FileSizesInBytes.Count == 0)
        {
            return "يجب اختيار ملف واحد على الأقل.";
        }

        var userId = _currentUserService.UserId;

        var result = await _usageService.CanUploadFilesAsync(
            userId,
            request.FileSizesInBytes,
            cancellationToken);

        if (!result.CanUpload)
        {
            return result.Message ?? "لا يمكن رفع الملفات لتجاوز الحد المسموح به.";
        }

        return null; // لا يوجد خطأ
    }

    // =============================================================
    // HELPER: Dynamic Response Creation for Frontend
    // =============================================================
    private TResponse CreateBadRequestResponse(string message)
    {
        if (typeof(TResponse).IsGenericType &&
            typeof(TResponse).GetGenericTypeDefinition() == typeof(Response<>))
        {
            var dataType = typeof(TResponse).GetGenericArguments()[0];

            // 1. إذا كانت الدالة BadRequest() داخل ResponseHandler دالة Static
            var staticMethod = typeof(ResponseHandler).GetMethod(nameof(ResponseHandler.BadRequest));
            if (staticMethod != null && staticMethod.IsStatic)
            {
                var genericMethod = staticMethod.MakeGenericMethod(dataType);
                return (TResponse)genericMethod.Invoke(null, new object[] { message })!;
            }

            // 2. إذا كانت غير static، يتم إنشاء instance من ResponseHandler واستدعائها
            var handlerInstance = Activator.CreateInstance<ResponseHandler>();
            var instanceMethod = typeof(ResponseHandler).GetMethod(nameof(ResponseHandler.BadRequest));
            if (instanceMethod != null)
            {
                var genericMethod = instanceMethod.MakeGenericMethod(dataType);
                return (TResponse)genericMethod.Invoke(handlerInstance, new object[] { message })!;
            }

            // 3. طريقة مباشرة كبديل ينشئ Response<T> مباشرة بـ Succeeded = false
            var responseType = typeof(Response<>).MakeGenericType(dataType);
            var responseInstance = Activator.CreateInstance(responseType);

            var messageProperty = responseType.GetProperty("Message");
            var succeededProperty = responseType.GetProperty("Succeeded");

            messageProperty?.SetValue(responseInstance, message);
            succeededProperty?.SetValue(responseInstance, false);

            return (TResponse)responseInstance!;
        }

        throw new InvalidOperationException(message);
    }
}