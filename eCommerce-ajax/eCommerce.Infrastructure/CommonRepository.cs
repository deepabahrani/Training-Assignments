using eCommerce.Application.Contracts;
using eCommerce.Dal;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

/// <summary>
/// Plain CRUD for any entity. Anything that is specific to one entity (includes, filters, sorting)
/// belongs in a dedicated repository such as <see cref="ProductRepository"/>, not in here.
/// </summary>
public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    protected readonly ECommerceDbContext _dbContext;

    public CommonRepository(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public virtual async Task<List<T>> GetAllAsync() =>
        await _dbContext.Set<T>().AsNoTracking().ToListAsync();

    public virtual async Task<T?> GetDetailsAsync(int id) =>
        await _dbContext.Set<T>().FindAsync(id);

    public virtual async Task InsertAsync(T item) =>
        await _dbContext.Set<T>().AddAsync(item);

    public virtual Task UpdateAsync(T item)
    {
        _dbContext.Entry(item).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(T item)
    {
        _dbContext.Set<T>().Remove(item);
        return Task.CompletedTask;
    }

    public virtual Task<int> SaveChangesAsync() => _dbContext.SaveChangesAsync();
}
