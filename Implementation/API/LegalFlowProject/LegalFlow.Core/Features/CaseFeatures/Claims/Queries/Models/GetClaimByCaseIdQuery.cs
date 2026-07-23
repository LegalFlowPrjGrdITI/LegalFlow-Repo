namespace LegalFlow.Core.Features.CaseFeatures.Claims.Queries.Models
{
    public class GetClaimByCaseIdQuery : IRequest<Response<ClaimResponse>>
    {
        public Guid CaseId { get; set; }
        public GetClaimByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }

    public class ClaimResponse
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string? Facts { get; set; }
        public string? Requests { get; set; }
        public decimal? Amount { get; set; }
    }
}