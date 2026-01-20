namespace LMS.Domain.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; set; }
    public ValidationException(IReadOnlyList<string> errors)
        : base("Validation failed")
    {
        Errors = errors;
    }

    public ValidationException(string message, IReadOnlyList<string> errors)
        : base(message)
    {
        Errors = errors;
    }
}
