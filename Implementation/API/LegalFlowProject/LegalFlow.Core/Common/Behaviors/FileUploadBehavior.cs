using LegalFlow.Application.Common.Interfaces;
using LegalFlow.Application.IServices.Usage;
using LegalFlow.Core.Common.Behaviors;
using MediatR;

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
        // Single File
        // =========================================================

        if (request is IFileUploadRequest singleFileRequest)
        {
            await ValidateSingleFileAsync(
                singleFileRequest,
                cancellationToken);

            return await next();
        }

        // =========================================================
        // Multiple Files
        // =========================================================

        if (request is IMultipleFileUploadRequest multipleFileRequest)
        {
            await ValidateMultipleFilesAsync(
                multipleFileRequest,
                cancellationToken);

            return await next();
        }

        // =========================================================
        // Not a File Upload Request
        // =========================================================

        return await next();
    }

    // =============================================================
    // SINGLE FILE
    // =============================================================

    private async Task ValidateSingleFileAsync(
        IFileUploadRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException(
                "يجب تسجيل الدخول أولاً.");
        }

        var userId =
            _currentUserService.UserId;

        var result =
            await _usageService.CanUploadFileAsync(
                userId,
                request.FileSizeInBytes,
                cancellationToken);

        if (!result.CanUpload)
        {
            throw new InvalidOperationException(
                result.Message ??
                "لا يمكن رفع الملف.");
        }
    }

    // =============================================================
    // MULTIPLE FILES
    // =============================================================

    private async Task ValidateMultipleFilesAsync(
        IMultipleFileUploadRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException(
                "يجب تسجيل الدخول أولاً.");
        }

        if (request.FileSizesInBytes is null ||
            request.FileSizesInBytes.Count == 0)
        {
            throw new InvalidOperationException(
                "يجب اختيار ملف واحد على الأقل.");
        }

        var userId =
            _currentUserService.UserId;

        var result =
            await _usageService.CanUploadFilesAsync(
                userId,
                request.FileSizesInBytes,
                cancellationToken);

        if (!result.CanUpload)
        {
            throw new InvalidOperationException(
                result.Message ??
                "لا يمكن رفع الملفات.");
        }
    }
}