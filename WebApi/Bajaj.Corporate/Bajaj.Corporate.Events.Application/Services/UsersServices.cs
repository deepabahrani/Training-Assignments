using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Events.Application.Services
{
    public class UsersService
    {
        private readonly ICommonRepository<User> _userRepository;
        public UsersService(ICommonRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User> GetUserDetails(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<int> InsertEmployee(User employee)
        {
            return await _userRepository.AddAsync(employee);
        }

        public async Task<int> UpdateEmployee(User employee)
        {
            return await _userRepository.UpdateAsync(employee);
        }

        public async Task<int> DeleteEmployee(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
    }
}