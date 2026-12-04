namespace eCommerce.Application.Contracts;

public interface ICommonRepository<T>
{
    Task<List<T>> GetAllAsync();

    /// <summary>Returns the entity, or null when no row has that id.</summary>
    Task<T?> GetDetailsAsync(int id);

    Task InsertAsync(T item);

    Task UpdateAsync(T item);

    Task DeleteAsync(T item);

    Task<int> SaveChangesAsync();
}
