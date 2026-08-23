namespace LegalFlow.Application.DTOs.Subscriptions;

public record SubscriptionPlanDto(
    Guid Id,
    string Name,
    decimal Price,
    int DailyAiQuota,
    int DailyDocumentAnalysisQuota,
    bool IsActive,
    bool IsLawyer
);

public record UserSubscriptionDto(
    Guid Id,
    Guid UserId,
    Guid PlanId,
    string PlanName,
    DateTime StartDate,
    DateTime? EndDate,
    bool IsActive,
    bool AutoRenew
);

public record UserUsageStatusDto(
    int DailyQuota,
    int RequestsUsedToday,
    int RemainingRequests,
    int DailyDocumentAnalysisQuota,
    int DocumentAnalysisUsedToday,
    int DocumentAnalysisRemaining,
    DateTime NextResetTimeUtc
);
