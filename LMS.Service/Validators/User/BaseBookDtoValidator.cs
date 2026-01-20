using FluentValidation;
using LMS.Domain.DTOs;

namespace LMS.Service.Validators.User;

public class BaseBookDtoValidator : AbstractValidator<BaseBookDto>
{
    public BaseBookDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required.")
            .MaximumLength(150).WithMessage("Author must not exceed 100 characters.");

        RuleFor(x => x.PublishedDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage($"Published date must be in the past.");
    }
}
