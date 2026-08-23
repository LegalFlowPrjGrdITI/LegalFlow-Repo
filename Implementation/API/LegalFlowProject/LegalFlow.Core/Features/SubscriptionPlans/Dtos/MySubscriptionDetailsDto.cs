namespace LegalFlow.Application.DTOs.Subscriptions;

public record MySubscriptionDetailsDto(
    Guid SubscriptionId,
    Guid PlanId,
    string PlanName,
    decimal Price,
    bool IsLawyer,
    bool IsActive,
    bool AutoRenew,

    int DailyAiQuota,
    int AiUsedToday,
    int AiRemainingToday,

    int DailyDocumentAnalysisQuota,
    int DocumentAnalysisUsedToday,
    int DocumentAnalysisRemainingToday,

    DateTime NextResetTimeUtc
);
