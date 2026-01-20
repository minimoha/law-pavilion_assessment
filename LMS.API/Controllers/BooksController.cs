using LMS.API.Models;
using LMS.Domain.DTOs;
using LMS.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        IBookService bookService,
        ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    /// <summary>
    /// Get all books (with optional search & pagination)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation(
            "GET /api/books | Search={Search}, Page={Page}, Size={Size}",
            search, pageNumber, pageSize);

        var books = await _bookService.GetAllAsync(search, pageNumber, pageSize);

        return Ok(ApiResponse<IEnumerable<BookDto>>.SuccessResponse(books));
    }


    /// <summary>
    /// Get a book by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET /api/book/{BookId} |", id);

        var book = await _bookService.GetByIdAsync(id);

        return Ok(ApiResponse<BookDto>.SuccessResponse(book));
    }

    /// <summary>
    /// Create a new book
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateBookDto bookDto)
    {
        _logger.LogInformation("POST /api/books | Payload: {@Book}", bookDto);

        var createdBook = await _bookService.CreateAsync(bookDto);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<BookDto>.SuccessResponse(
                createdBook,
                "Book created successfully"));
    }

    /// <summary>
    /// Update an existing book
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateBookDto bookDto)
    {
        _logger.LogInformation("PUT /api/books/{Id}", id);

        await _bookService.UpdateAsync(id, bookDto);

        return Ok(ApiResponse<string>.SuccessResponse(
            "Book updated successfully"));
    }

    /// <summary>
    /// Delete a book by ID
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        _logger.LogInformation("DELETE /api/books/{Id}", id);

        await _bookService.DeleteAsync(id);

        return Ok(ApiResponse<string>.SuccessResponse(
            "Book deleted successfully"));
    }
}