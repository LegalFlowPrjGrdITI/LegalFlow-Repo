namespace LegalFlow.Application.DTOs.Subscriptions;

public record SubscriptionPlanDto(
    Guid Id,
    string Name,
    decimal Price,
    int DailyAiQuota,
    long MaxFileSizeInBytes,
    long StorageLimitInBytes,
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
    long MaxFileSizeInBytes,
    long StorageLimitInBytes,
    long UsedStorageInBytes,
    DateTime NextResetTimeUtc
);