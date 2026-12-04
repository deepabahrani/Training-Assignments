using eCommerce.Application.Contracts;
using eCommerce.Dal;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    protected readonly ECommerceDbContext Db;

    public CommonRepository(ECommerceDbContext db)
    {
        Db = db;
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await Db.Set<T>().AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> GetDetailsAsync(int id)
    {
        return await Db.Set<T>().FindAsync(id);
    }

    public virtual async Task InsertAsync(T item)
    {
        await Db.Set<T>().AddAsync(item);
    }

    public virtual Task UpdateAsync(T item)
    {
        Db.Set<T>().Update(item);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(T item)
    {
        Db.Set<T>().Remove(item);
        return Task.CompletedTask;
    }

    public virtual async Task<int> SavesChangesAsync()
    {
        return await Db.SaveChangesAsync();
    }
}
