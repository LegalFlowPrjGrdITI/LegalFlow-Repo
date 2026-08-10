

namespace LegalFlow.Core.Features.Cases.Queries.Models;

public class GetMyActiveCasesQuery : IRequest<Response<List<GetMyActiveCasesResponse>>>
{
    public Guid LawyerId { get; set; }
}

public class GetMyActiveCasesResponse
{
    public Guid CaseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
}