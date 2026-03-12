using FluentValidation;
using Skyworx.API.DTOs.Auth;

namespace Skyworx.API.Validators.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email wajib diisi")
            .EmailAddress().WithMessage("Format email tidak valid");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name wajib diisi")
            .MaximumLength(100).WithMessage("Name maksimal 100 karakter");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password wajib diisi")
            .MinimumLength(6).WithMessage("Password minimal 6 karakter");
    }
}