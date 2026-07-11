using LegalFlow.Core.Features.AI.QdrantClientFeature.Queries.Models;

namespace LegalFlow.Core.Features.AI.PromptBuilding.Queries.Models;

public sealed record PromptBuilderCommand(string Question,
    IEnumerable<SearchResult> Context)
    : IRequest<string>;
