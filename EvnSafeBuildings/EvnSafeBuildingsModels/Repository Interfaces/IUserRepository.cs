using EvnSafeBuildingsModels.Models;

namespace EvnSafeBuildingsModels.Repository_Interfaces;

public interface IUserRepository
{
    Task<long> CreateAsync(User user);
    Task<User?> GetByIdAsync(long id);
    Task<User?> GetByUsernameAsync(string username);
    Task<IEnumerable<User>> GetAllAsync();
}
