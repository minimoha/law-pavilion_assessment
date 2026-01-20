using LMS.Data.DbContexts.Interfaces;
using LMS.Data.Repositories.Interfaces;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LMS.Data.Repositories.Implementations;


public class BookRepository : IBookRepository
{
    private readonly IAppDbContext _context;
    private readonly ILogger<BookRepository> _logger;

    public BookRepository(
        IAppDbContext context,
        ILogger<BookRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Book>> GetAllAsync(
        string search,
        int pageNumber,
        int pageSize)
    {
        _logger.LogInformation(
            "Fetching books | Search: {Search}, Page: {PageNumber}, Size: {PageSize}",
            search, pageNumber, pageSize);

        IQueryable<Book> query = _context.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b =>
                b.Title.Contains(search) ||
                b.Author.Contains(search));

            _logger.LogDebug("Search filter applied: {Search}", search);
        }

        var books = await query
            .OrderBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        _logger.LogInformation("Fetched {Count} books", books.Count);

        return books;
    }

    public async Task<Book> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching book with ID {BookId}", id);

        var book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            _logger.LogWarning("Book with ID {BookId} not found", id);
        }

        return book;
    }

    public async Task AddAsync(Book book)
    {
        _logger.LogInformation("Adding new book: {@Book}", book);

        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book added successfully with ID {BookId}", book.Id);
    }

    public async Task UpdateAsync(Book book)
    {
        _logger.LogInformation("Updating book with ID {BookId}", book.Id);

        _context.Books.Update(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book updated successfully with ID {BookId}", book.Id);
    }

    public async Task DeleteAsync(Book book)
    {
        _logger.LogInformation("Deleting book with ID {BookId}", book.Id);

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book deleted successfully with ID {BookId}", book.Id);
    }

    public async Task<bool> ExistsByTitleAndAuthorAsync(string title, string author)
    {
        return await _context.Books.AnyAsync(b =>
            b.Title == title && b.Author == author);
    }

    public async Task<bool> ExistsByIsbnAsync(string isbn)
    {
        return await _context.Books.AnyAsync(b => b.ISBN == isbn);
    }

    public async Task<bool> ExistsByIsbnExceptIdAsync(string isbn, int id)
    {
        return await _context.Books.AnyAsync(b =>
            b.ISBN == isbn && b.Id != id);
    }
}
