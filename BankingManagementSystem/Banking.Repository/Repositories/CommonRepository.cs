using Banking.DAL.Context;
using Banking.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Banking.Repository.Repositories;

public class CommonRepository<T>(BankingContext context) : ICommonRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet = context.Set<T>();
    public Task<List<T>> GetAllAsync() => _dbSet.AsNoTracking().ToListAsync();
    public Task<T?> GetByIdAsync(int id) => _dbSet.FindAsync(id).AsTask();
    public async Task InsertAsync(T entity) => await _dbSet.AddAsync(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity is not null) _dbSet.Remove(entity);
    }
    public Task SaveAsync() => context.SaveChangesAsync();
}
