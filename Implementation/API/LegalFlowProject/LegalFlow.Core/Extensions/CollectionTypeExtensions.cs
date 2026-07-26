using LegalFlow.Entities.Enums.AI;
using LegalFlow.Infrastructure.AI.Constants;

namespace LegalFlow.Core.Extensions;

public static class CollectionTypeExtensions
{
    public static string ToCollectionName(this CollectionType type)
        => type switch
        {
            CollectionType.Admin => QdrantCollections.Admin,
            CollectionType.Lawyer => QdrantCollections.Lawyer,
            CollectionType.LawyerAndClient => QdrantCollections.LawyerCase,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
}