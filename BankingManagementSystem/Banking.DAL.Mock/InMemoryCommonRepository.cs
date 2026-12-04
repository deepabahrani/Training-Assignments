using Banking.Repository.Contracts;

namespace Banking.DAL.Mock;

// Lightweight mock repository for practice/testing; production uses Banking.Repository.CommonRepository.
public class InMemoryCommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly List<T> _items = new();
    public Task<List<T>> GetAllAsync() => Task.FromResult(_items.ToList());
    public Task<T?> GetByIdAsync(int id) => Task.FromResult<T?>(_items.ElementAtOrDefault(id));
    public Task InsertAsync(T entity) { _items.Add(entity); return Task.CompletedTask; }
    public void Update(T entity) { }
    public Task DeleteAsync(int id) { if (id >= 0 && id < _items.Count) _items.RemoveAt(id); return Task.CompletedTask; }
    public Task SaveAsync() => Task.CompletedTask;
}
