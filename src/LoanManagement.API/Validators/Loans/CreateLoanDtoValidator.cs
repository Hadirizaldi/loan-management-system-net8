using FluentValidation;
using LoanManagement.API.DTOs.Loans;

namespace LoanManagement.API.Validators.Loans;

public class CreateLoanDtoValidator : AbstractValidator<CreateLoanDto>
{
    public CreateLoanDtoValidator()
    {
        RuleFor(x => x.Plafon)
            .NotEmpty().WithMessage("Plafon wajib diisi")
            .GreaterThan(0).WithMessage("Plafon tidak boleh negatif atau nol")
            .LessThanOrEqualTo(1000000000000).WithMessage("Plafon terlalu besar");

        RuleFor(x => x.Bunga)
            .NotEmpty().WithMessage("Bunga wajib diisi")
            .InclusiveBetween(0, 100).WithMessage("Bunga harus antara 0-100%");

        RuleFor(x => x.Tenor)
            .NotEmpty().WithMessage("Tenor wajib diisi")
            .GreaterThan(0).WithMessage("Tenor tidak boleh negatif atau nol")
            .LessThanOrEqualTo(360).WithMessage("Tenor maksimal 360 bulan (30 tahun)");
    }
}