using LegalFlow.Infrastructure.Filters.BaseSpecifications;
using System.Linq.Expressions;

namespace LegalFlow.Infrastructure.IRepository.Base;

public class PagedResult<T>
{

    public List<T> Items { get; set; } = new List<T>();
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public PagedResult() { }

    public PagedResult(List<T> items, int totalCount, int pageIndex, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageIndex = pageIndex;
        PageSize = pageSize;
    }

}

public interface IGenericRepository<T>
{
    // -------------------- Create
    Task<T> AddAsync(T entity);
    Task AddRangeAsync(ICollection<T> entities);

    // -------------------- Read
    Task<bool> IsNameExistExceptSelf(Expression<Func<T, bool>> predicate);
    Task<T> GetByIdAsync(Guid id);
    Task<int> CountAsync();

    // get data using pagination  with  condition
    Task<PagedResult<T>> GetPagedQuery(int pageIndex, int pageSize, BaseSpecification<T> specification);
    IQueryable<T> GetTableNoTracking(BaseSpecification<T>? specification = null);
    //IQueryable<T> GetTableNoTracking();
    IQueryable<T> GetTableAsTracking();
    Task<T> GetByIdWithIncludeAsync(Guid id, params Expression<Func<T, object>>[] includes);
    Task<T> GetByConditionAsync(Guid id, params Expression<Func<T, bool>>[] conditions);
    Task<List<T>> GetByConditionAsync(params Expression<Func<T, bool>>[] conditions);

    Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> predicate);

    // -------------------- Update
    Task UpdateAsync(T entity);
    Task UpdateRangeAsync(ICollection<T> entities);

    // -------------------- Delete
    Task DeleteRangeAsync(ICollection<T> entities);
    Task DeleteAsync(T entity);

    // -------------------- Save Changes 
    Task SaveChangesAsync();

    // -------------------- Transaction
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task CommitAsync();
    Task RollBackAsync();


    IQueryable<T> GetTableNoTracking();
}


