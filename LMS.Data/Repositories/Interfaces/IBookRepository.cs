using LMS.Domain.Entities;

namespace LMS.Data.Repositories.Interfaces;

public interface IBookRepository
{
    Task AddAsync(Book book);
    Task DeleteAsync(Book book);
    Task<IEnumerable<Book>> GetAllAsync(string search, int pageNumber, int pageSize);
    Task<Book> GetByIdAsync(int id);
    Task UpdateAsync(Book book);
    Task<bool> ExistsByTitleAndAuthorAsync(string title, string author);
    Task<bool> ExistsByIsbnAsync(string isbn);
    Task<bool> ExistsByIsbnExceptIdAsync(string isbn, int id);
}
