namespace Banking.Repository.Contracts;

public interface ICommonRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task InsertAsync(T entity);
    void Update(T entity);
    Task DeleteAsync(int id);
    Task SaveAsync();
}
