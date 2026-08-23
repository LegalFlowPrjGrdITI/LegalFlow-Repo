using LegalFlow.Application.DTOs.Subscriptions;

namespace LegalFlow.Application.Features.Subscriptions.Commands.UpdateSubscriptionPlan;

public record UpdateSubscriptionPlanCommand(
    Guid PlanId,
    string Name,
    decimal Price,
    int DailyAiQuota,
    int DailyDocumentAnalysisQuota
) : IRequest<Response<SubscriptionPlanDto>>;
