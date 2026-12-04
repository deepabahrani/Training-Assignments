
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class DepartmentsService
{
    private readonly ICommonRepository<Department> _departmentRepository;

    public DepartmentsService(ICommonRepository<Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<List<Department>> GetAllDepartmentsAsync()
    {
        return await _departmentRepository.GetAllAsync();
    }

    public async Task<Department> GetDepartmentDetails(int id)
    {
        return await _departmentRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertDepartment(Department department)
    {
        return await _departmentRepository.AddAsync(department);
    }

    public async Task<int> UpdateDepartment(Department department)
    {
        return await _departmentRepository.UpdateAsync(department);
    }

    public async Task<int> DeleteDepartment(int id)
    {
        return await _departmentRepository.DeleteAsync(id);
    }
}
