
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services
{
    public class OrganizationsService
    {
        private readonly ICommonRepository<Organization> _organizationRepository;

        public OrganizationsService(ICommonRepository<Organization> organizationRepository)
        {
            _organizationRepository = organizationRepository;
        }

        public async Task<List<Organization>> GetAllOrganizationsAsync()
        {
            return await _organizationRepository.GetAllAsync();
        }

        public async Task<Organization> GetOrganizationDetails(int id)
        {
            return await _organizationRepository.GetByIdAsync(id);
        }

        public async Task<int> InsertOrganization(Organization organization)
        {
            return await _organizationRepository.AddAsync(organization);
        }

        public async Task<int> UpdateOrganization(Organization organization)
        {
            return await _organizationRepository.UpdateAsync(organization);
        }

        public async Task<int> DeleteOrganization(int id)
        {
            return await _organizationRepository.DeleteAsync(id);
        }
    }
}
