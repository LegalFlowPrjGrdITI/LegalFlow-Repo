namespace LegalFlow.Core.Wrappers;

public static class QueryableExtensions
{
    public static async Task<PaginatedResult<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> source,
        int pageNumber,
        int pageSize)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(source);

        pageNumber = Math.Max(1, pageNumber);

        pageSize = pageSize switch
        {
            <= 0 => 10,
            > 100 => 100,
            _ => pageSize
        };

        source = source.AsNoTracking();

        var count = await source.CountAsync();

        var items = count == 0
            ? new List<T>()
            : await source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        return PaginatedResult<T>.Success(
            items,
            count,
            pageNumber,
            pageSize);
    }
}