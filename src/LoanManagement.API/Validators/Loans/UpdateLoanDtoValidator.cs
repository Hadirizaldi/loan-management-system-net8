using FluentValidation;
using LoanManagement.API.DTOs.Loans;

namespace LoanManagement.API.Validators.Loans;

public class UpdateLoanDtoValidator : AbstractValidator<UpdateLoanDto>
{
    public UpdateLoanDtoValidator()
    {
        
        RuleFor(x => x.Plafon)
            .GreaterThan(0).WithMessage("Plafon tidak boleh negatif atau nol")
            .LessThanOrEqualTo(1000000000000).WithMessage("Plafon terlalu besar")
            .When(x => x.Plafon.HasValue);

        RuleFor(x => x.Bunga)
            .InclusiveBetween(0, 100).WithMessage("Bunga harus antara 0-100%")
            .When(x => x.Bunga.HasValue);

        RuleFor(x => x.Tenor)
            .GreaterThan(0).WithMessage("Tenor tidak boleh negatif atau nol")
            .LessThanOrEqualTo(360).WithMessage("Tenor maksimal 360 bulan (30 tahun)")
            .When(x => x.Tenor.HasValue);

        RuleFor(x => x.Angsuran)
            .GreaterThan(0).WithMessage("Angsuran tidak boleh negatif atau nol")
            .When(x => x.Angsuran.HasValue);
    }
}