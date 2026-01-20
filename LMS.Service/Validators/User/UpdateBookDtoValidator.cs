using FluentValidation;
using LMS.Domain.DTOs;

namespace LMS.Service.Validators.User;

public class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator()
    {
        Include(new BaseBookDtoValidator());
    }
}
