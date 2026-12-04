using Banking.Application.Contracts;
using Banking.Repository.Contracts;

namespace Banking.Application.Services;

public class CommonService<T>(ICommonRepository<T> repository) : ICommonService<T> where T : class
{
    public Task<List<T>> GetAllAsync() => repository.GetAllAsync();
    public Task<T?> GetByIdAsync(int id) => repository.GetByIdAsync(id);
    public async Task AddAsync(T entity) { await repository.InsertAsync(entity); await repository.SaveAsync(); }
    public async Task UpdateAsync(T entity) { repository.Update(entity); await repository.SaveAsync(); }
    public async Task DeleteAsync(int id) { await repository.DeleteAsync(id); await repository.SaveAsync(); }
}
