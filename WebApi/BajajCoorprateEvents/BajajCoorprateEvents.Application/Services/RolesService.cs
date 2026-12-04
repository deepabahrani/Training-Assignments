using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class RolesService
{
    private readonly ICommonRepository<Role> _roleRepository;
    public RolesService(ICommonRepository<Role> roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<List<Role>> GetAllRolesAsync()
    {
        return await _roleRepository.GetAllAsync();
    }

    public async Task<Role> GetRoleDetails(int id)
    {
        return await _roleRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertRole(Role role)
    {
        return await _roleRepository.AddAsync(role);
    }

    public async Task<int> UpdateRole(Role role)
    {
        return await _roleRepository.UpdateAsync(role);
    }

    public async Task<int> DeleteRole(int id)
    {
        return await _roleRepository.DeleteAsync(id);
    }

}
