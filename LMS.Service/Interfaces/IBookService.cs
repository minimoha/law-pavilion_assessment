using LMS.Domain.DTOs;

namespace LMS.Service.Interfaces;

public interface IBookService
{
    Task<BookDto> CreateAsync(CreateBookDto bookDto);
    Task DeleteAsync(int id);
    Task<IEnumerable<BookDto>> GetAllAsync(string search, int pageNumber, int pageSize);
    Task<BookDto> GetByIdAsync(int bookId);
    Task UpdateAsync(int id, UpdateBookDto bookDto);
}
