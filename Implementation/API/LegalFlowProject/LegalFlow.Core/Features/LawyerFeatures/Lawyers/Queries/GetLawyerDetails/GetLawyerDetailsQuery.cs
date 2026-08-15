namespace LegalFlow.Core.Features.LawyerFeatures.Lawyers.Queries.GetLawyerDetails
{


    public record GetLawyersListQuery(Guid id) : IRequest<Response<LawyerDetails>>;

}
