namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

public class LawyerClientCaseResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ClientName { get; set; }
}
