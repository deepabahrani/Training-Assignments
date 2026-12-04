using Microsoft.EntityFrameworkCore;
using Bajaj.Events.Application;
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Dal;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Infrastructure
{
    public class CommonRepository<T> : ICommonRepository<T> where T : class
    {
        private readonly BajajEventsDbContext _dbContext;

        public CommonRepository(BajajEventsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            var query = _dbContext.Set<T>()
                .AsNoTracking();
            return await query.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<int> UpdateAsync(T entity)
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _dbContext.Set<T>().FindAsync(id);

            _dbContext.Set<T>().Remove(entity);
            return await _dbContext.SaveChangesAsync();
        }
    }

}
