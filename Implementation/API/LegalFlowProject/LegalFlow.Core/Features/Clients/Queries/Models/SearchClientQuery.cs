using LegalFlow.Core.Features.Clients.Queries.Results;


namespace LegalFlow.Core.Features.Clients.Queries.Models
{
    public class SearchClientQuery : IRequest<Response<List<ClientResponse>>>
    {
        public string SearchTerm { get; set; } = string.Empty;
    }
}
