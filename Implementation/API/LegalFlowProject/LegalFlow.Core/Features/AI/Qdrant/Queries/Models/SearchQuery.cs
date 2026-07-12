using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Core.Features.AI.Qdrant.Queries.Models;


public sealed record SearchQuery(string Question)
    : IRequest<Response<List<SearchResult>>>;
