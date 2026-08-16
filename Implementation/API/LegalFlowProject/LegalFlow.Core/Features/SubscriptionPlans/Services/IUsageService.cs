using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.IServices.Usage;


public interface IUsageService
{
    Task<bool> CanUseAiAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task RecordAiUsageAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<(bool CanUpload, string? Message)> CanUploadFileAsync(
        Guid userId,
        long newFileSizeInBytes,
        CancellationToken cancellationToken = default);

    Task<UserUsageStatusDto> GetUserUsageStatusAsync(
   Guid userId,
   CancellationToken cancellationToken = default);
    Task<(bool CanUpload, string? Message)> CanUploadFilesAsync(
        Guid userId,
        IReadOnlyCollection<long> newFilesSizesInBytes,
        CancellationToken cancellationToken = default);

    Task<bool> CanAnalyzeDocumentAsync(
Guid userId,
CancellationToken cancellationToken = default);

    Task RecordDocumentAnalysisAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
