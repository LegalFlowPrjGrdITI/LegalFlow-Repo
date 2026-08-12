namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Agent;

public class AgentDecision
{
    public AgentActionType ActionType { get; set; }
    public string RefinedQuery { get; set; } = string.Empty;
    public string Reasoning { get; set; } = string.Empty;
}
