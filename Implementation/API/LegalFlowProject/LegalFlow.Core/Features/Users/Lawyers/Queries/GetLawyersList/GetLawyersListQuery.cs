namespace LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyersList;

public record GetLawyersListAssignQuery(string? id = null) : IRequest<Response<List<LawyersList>>>;
