using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data.DbContexts.Interfaces;

public interface IAppDbContext
{
    DbSet<Book> Books { get; }
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
