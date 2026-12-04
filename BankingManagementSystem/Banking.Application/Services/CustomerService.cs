using Banking.Application.Contracts;
using Banking.Entities.Models;
using Banking.Repository.Contracts;

namespace Banking.Application.Services;

public class CustomerService(ICommonRepository<Customer> repository) : ICustomerService
{
    public Task<List<Customer>> GetAllAsync() => repository.GetAllAsync();
    public Task<Customer?> GetByIdAsync(int id) => repository.GetByIdAsync(id);
    public async Task<Customer> CreateAsync(Customer customer)
    {
        customer.CustomerId = 0; customer.CreatedOn = DateTime.UtcNow; customer.IsActive = true;
        await repository.InsertAsync(customer); await repository.SaveAsync(); return customer;
    }
    public async Task<bool> UpdateAsync(int id, Customer customer)
    {
        var existing = await repository.GetByIdAsync(id); if (existing is null) return false;
        existing.FullName = customer.FullName; existing.Email = customer.Email; existing.Phone = customer.Phone; existing.Address = customer.Address;
        repository.Update(existing); await repository.SaveAsync(); return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id); if (existing is null) return false;
        existing.IsActive = false; repository.Update(existing); await repository.SaveAsync(); return true;
    }
}
