namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Agent;

public class AgentDecision
{
    public LegalIntentType ActionType { get; set; }
    public string RefinedQuery { get; set; } = string.Empty;
    public string Reasoning { get; set; } = string.Empty;
}
public class FieldAnalysisContext
{
    public string TemplateId { get; set; }
    public string TemplateName { get; set; }
    public string SectionTitle { get; set; }
    public string FieldLabel { get; set; }
    public string FieldValue { get; set; }
}