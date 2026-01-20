using LMS.Data.DbContexts.Interfaces;
using LMS.Data.Repositories.Interfaces;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.Data.Repositories.Implementations;


public class UserRepository : IUserRepository
{
    private readonly IAppDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(
        IAppDbContext context,
        ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(User user)
    {
        _logger.LogInformation("Creating new user: {Username}", user.Username);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User> GetByUsernameAsync(string username)
    {
        _logger.LogInformation("Fetching user by username: {Username}", username);

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<bool> ExistsByIdAsync(int userId)
    {
        return await _context.Users.AnyAsync(u => u.Id == userId);
    }
}
