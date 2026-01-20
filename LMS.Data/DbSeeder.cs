using LMS.Data.DbContexts.Interfaces;
using LMS.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace LMS.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        IAppDbContext context,
        ILogger logger)
    {
        if (context.Books.Any())
        {
            logger.LogInformation("Database already contains book data. Skipping seeding.");
            return;
        }

        logger.LogInformation("Seeding initial book data...");

        var books = new List<Book>
        {
            new Book
            {
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                ISBN = "9780743273565",
                PublishedDate = new DateTime(1925, 04, 10)
            },
            new Book
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "9780132350884",
                PublishedDate = new DateTime(2008, 8, 1)
            },
            new Book
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                ISBN = "9780201616224",
                PublishedDate = new DateTime(1999, 10, 30)
            },
            new Book
            {
                Title = "Design Patterns",
                Author = "Erich Gamma",
                ISBN = "9780201633610",
                PublishedDate = new DateTime(1994, 10, 21)
            }
        };

        context.Books.AddRange(books);
        await context.SaveChangesAsync();

        logger.LogInformation("Book seeding completed successfully.");
    }
}