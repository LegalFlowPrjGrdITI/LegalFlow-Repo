namespace LegalFlow.Infrastructure.AI.Results;

public class DocumentAnalysisResultDTO
{
    public bool HasIssues { get; set; }
    public string IssueSummary { get; set; } = string.Empty;
    public Dictionary<string, object> Details { get; set; } = new();
    public List<string> SupportingChunks { get; set; } = new();
}