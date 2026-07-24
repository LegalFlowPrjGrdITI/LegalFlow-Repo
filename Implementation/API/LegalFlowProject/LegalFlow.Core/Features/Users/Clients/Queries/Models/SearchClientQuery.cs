using LegalFlow.Core.Features.Users.Clients.Queries.Results;


namespace LegalFlow.Core.Features.Users.Clients.Queries.Models
{
    public class SearchClientQuery : IRequest<Response<List<ClientResponse>>>
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
