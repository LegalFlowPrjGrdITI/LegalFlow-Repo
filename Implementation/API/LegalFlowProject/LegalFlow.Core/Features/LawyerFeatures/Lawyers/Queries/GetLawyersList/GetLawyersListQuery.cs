namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyersList;

public record GetLawyersListAssignQuery(string? id = null) : IRequest<Response<List<LawyersList>>>;
