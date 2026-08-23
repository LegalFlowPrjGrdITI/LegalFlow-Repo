using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.IServices.Usage;

/// <summary>
/// الحدود اليومية للاستخدام. الاشتراك بقى على حاجتين بس:
/// محادثات الـ AI وتحليل المستندات. مفيش حدود على رفع الملفات ولا المساحة.
/// </summary>
public interface IUsageService
{
    Task<bool> CanUseAiAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task RecordAiUsageAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> CanAnalyzeDocumentAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task RecordDocumentAnalysisAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserUsageStatusDto> GetUserUsageStatusAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
