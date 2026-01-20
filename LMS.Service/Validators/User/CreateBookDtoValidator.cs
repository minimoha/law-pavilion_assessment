using FluentValidation;
using LMS.Domain.DTOs;

namespace LMS.Service.Validators.User;

public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        Include(new BaseBookDtoValidator());
    }
}
