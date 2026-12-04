using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contracts
{
    public interface ICommonRepository<T>
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<int> AddAsync(T entity);
        Task<int> UpdateAsync(T entity);
        Task<int> DeleteAsync(int id);
        Task<int> AddAsync(User employee);
        Task<int> UpdateAsync(User employee);
    }
}