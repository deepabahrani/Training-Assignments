using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services
{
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

    }
}