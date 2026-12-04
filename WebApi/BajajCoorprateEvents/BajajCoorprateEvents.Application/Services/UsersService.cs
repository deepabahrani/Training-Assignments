using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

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

    public async Task<int> InsertUser(User user)
    {
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
        return await _userRepository.AddAsync(user);
    }

    public async Task<int> UpdateUser(User user)
    {
        return await _userRepository.UpdateAsync(user);
    }

    public async Task<int> DeleteUser(int id)
    {
        return await _userRepository.DeleteAsync(id);
    }
}
