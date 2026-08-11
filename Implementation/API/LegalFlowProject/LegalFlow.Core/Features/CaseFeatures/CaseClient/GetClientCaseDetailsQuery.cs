using LegalFlow.Core.Features.ClientCaseDetails.Queries.Results;

public sealed record GetClientCaseDetailsQuery(
    Guid CaseId
) : IRequest<Response<ClientCaseDetailsResponse>>;