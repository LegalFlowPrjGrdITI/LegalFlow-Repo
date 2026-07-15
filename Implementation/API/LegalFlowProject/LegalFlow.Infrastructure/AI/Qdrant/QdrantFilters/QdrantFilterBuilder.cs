using LegalFlow.Infrastructure.AI.Results;
using Qdrant.Client.Grpc;
using Condition = Qdrant.Client.Grpc.Condition;

namespace LegalFlow.Infrastructure.AI.Qdrant.QdrantFilters;

public static class QdrantFilterBuilder
{
    public static Filter Build(List<FilterItemDTO> filters)
    {
        var filter = new Filter();

        if (filters == null || filters.Count == 0)
            return filter;

        foreach (var item in filters)
        {
            filter.Must.Add(new Condition
            {
                Field = new FieldCondition
                {
                    Key = item.Key,
                    Match = new Match { Keyword = item.Value }
                }
            });
        }

        return filter;
    }
}
