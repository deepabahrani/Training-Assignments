
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EmployeesService
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeesService(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee> GetEmployeeDetails(int id)
    {
        return await _employeeRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEmployee(Employee employee)
    {
        return await _employeeRepository.AddAsync(employee);
    }

    public async Task<int> UpdateEmployee(Employee employee)
    {
        return await _employeeRepository.UpdateAsync(employee);
    }

    public async Task<int> DeleteEmployee(int id)
    {
        return await _employeeRepository.DeleteAsync(id);
    }
}
