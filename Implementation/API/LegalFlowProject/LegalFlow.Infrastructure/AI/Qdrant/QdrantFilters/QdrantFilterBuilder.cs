using Qdrant.Client.Grpc;
using Condition = Qdrant.Client.Grpc.Condition;

namespace LegalFlow.Infrastructure.AI.Qdrant.QdrantFilters;

public static class QdrantFilterBuilder
{
    public static Filter Build(IEnumerable<FilterItemDTO> filters)
    {
        if (filters == null || !filters.Any())
            return null;

        var filter = new Filter();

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
