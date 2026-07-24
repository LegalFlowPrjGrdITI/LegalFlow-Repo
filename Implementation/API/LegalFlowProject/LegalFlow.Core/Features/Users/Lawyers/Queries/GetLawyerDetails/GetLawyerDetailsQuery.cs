namespace LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerDetails
{


    public record GetLawyersListQuery(Guid id) : IRequest<Response<LawyerDetails>>;

}
