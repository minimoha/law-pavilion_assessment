namespace LMS.Domain.DTOs;

public class CreateBookDto : BaseBookDto
{

}

public class UpdateBookDto : BaseBookDto
{
}

public abstract class BaseBookDto
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
}




public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
}


public class RegisterRequestDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}


public class LoginRequestDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}


public class AuthResponseDto
{
    public string Username { get; set; }
    public string Token { get; set; }
}
