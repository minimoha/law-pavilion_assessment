using AutoMapper;
using LMS.Data.Repositories.Interfaces;
using LMS.Domain.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Exceptions;
using LMS.Service.Interfaces;
using LMS.Service.Validators.User;
using Microsoft.Extensions.Logging;
using ValidationException = LMS.Domain.Exceptions.ValidationException;


namespace LMS.Service.Implementations;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<BookService> _logger;

    public BookService(
        IBookRepository bookRepository,
        IMapper mapper,
        ILogger<BookService> logger)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync(
        string search,
        int pageNumber,
        int pageSize)
    {
        _logger.LogInformation(
            "Service: GetAll books | Search={Search}, Page={Page}, Size={Size}",
            search, pageNumber, pageSize);

        if (pageNumber <= 0)
            pageNumber = 1;

        if (pageSize <= 0)
            pageSize = 10;

        var books = await _bookRepository.GetAllAsync(search, pageNumber, pageSize);
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }


    public async Task<BookDto> GetByIdAsync(int bookId)
    {
        _logger.LogInformation(
            "Service: Fetching book with ID {BookId}", bookId);

        var book = await _bookRepository.GetByIdAsync(bookId);

        if (book is null)
            throw new NotFoundException($"Book with ID {bookId} not found");

        return _mapper.Map<BookDto>(book);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto bookDto)
    {
        _logger.LogInformation("Service: Creating book {@Book}", bookDto);

        var validationResults = new CreateBookDtoValidator().Validate(bookDto);

        if (!validationResults.IsValid)
        {
            var errors = validationResults.Errors.Select(e => e.ErrorMessage).ToList();
            throw new ValidationException(errors);
        }

        if (await _bookRepository.ExistsByTitleAndAuthorAsync(bookDto.Title, bookDto.Author))
            throw new ValidationException(new List<string> { "A book with the same title and author already exists" });

        if (!string.IsNullOrWhiteSpace(bookDto.ISBN) && await _bookRepository.ExistsByIsbnAsync(bookDto.ISBN))
            throw new ValidationException(new List<string> { "A book with the same ISBN already exists" });

        var book = _mapper.Map<Book>(bookDto);
        await _bookRepository.AddAsync(book);

        _logger.LogInformation(
            "Service: Book created successfully with ID {BookId}",
            book.Id);

        return _mapper.Map<BookDto>(book);
    }

    public async Task UpdateAsync(int id, UpdateBookDto bookDto)
    {
        _logger.LogInformation("Service: Updating book with ID {BookId}", id);

        var validationResults = new UpdateBookDtoValidator().Validate(bookDto);

        if (!validationResults.IsValid)
        {
            var errors = validationResults.Errors.Select(e => e.ErrorMessage).ToList();
            throw new ValidationException(errors);
        }

        var existingBook = await _bookRepository.GetByIdAsync(id);

        if (existingBook is null)
            throw new NotFoundException($"Book with ID {id} not found");

        if (await _bookRepository.ExistsByTitleAndAuthorAsync(
       bookDto.Title, bookDto.Author) &&
       (existingBook.Title != bookDto.Title ||
        existingBook.Author != bookDto.Author))
        {
            throw new ValidationException(new List<string>
        {
            "A book with the same title and author already exists"
        });
        }

        if (await _bookRepository.ExistsByIsbnExceptIdAsync(bookDto.ISBN, id))
        {
            throw new ValidationException(new List<string>
        {
            "A book with the same ISBN already exists"
        });
        }

        existingBook.Title = bookDto.Title;
        existingBook.Author = bookDto.Author;
        existingBook.ISBN = bookDto.ISBN;
        existingBook.PublishedDate = bookDto.PublishedDate;

        await _bookRepository.UpdateAsync(existingBook);

        _logger.LogInformation(
            "Service: Book with ID {BookId} updated successfully",
            id);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Service: Deleting book with ID {BookId}", id);

        var book = await _bookRepository.GetByIdAsync(id);

        if (book is null)
            throw new NotFoundException($"Book with ID {id} not found");

        await _bookRepository.DeleteAsync(book);

        _logger.LogInformation(
            "Service: Book with ID {BookId} deleted successfully",
            id);
    }
}