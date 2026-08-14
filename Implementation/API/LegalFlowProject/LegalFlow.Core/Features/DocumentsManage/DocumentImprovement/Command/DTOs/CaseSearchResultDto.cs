namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;

public class CaseSearchResultDto
{
    public Guid CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public string CaseTitle { get; set; } = string.Empty;
    public string CaseStatus { get; set; } = string.Empty;
    public string CourtName { get; set; } = string.Empty;
    public double MatchingScore { get; set; }

    // The exact matched snippet extracted from Qdrant Payload
    public string MatchedSnippet { get; set; } = string.Empty;

    // Indicates where the match occurred (e.g., "CaseSummary", "DocumentChunk")
    public string MatchedSourceType { get; set; } = string.Empty;
}