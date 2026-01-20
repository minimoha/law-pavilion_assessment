using LMS.Domain.Entities;

namespace LMS.Data.Repositories.Interfaces;

public interface IUserRepository
{
    Task AddAsync(User user);
    Task<User> GetByUsernameAsync(string username);
    Task<bool> ExistsByIdAsync(int userId);
}
