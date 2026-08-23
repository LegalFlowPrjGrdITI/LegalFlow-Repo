using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.CreateSubscriptionPlan;

public record CreateSubscriptionPlanCommand(
    string Name,
    decimal Price,
    int DailyAiQuota,
    int DailyDocumentAnalysisQuota,
    bool IsLawyer
) : IRequest<Response<SubscriptionPlanDto>>;
