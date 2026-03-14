using FluentValidation;
using LoanManagement.API.DTOs.Calculations;

namespace LoanManagement.API.Validators.Calculations;

public class CalculateInstallmentDtoValidator : AbstractValidator<CalculateInstallmentDto>
{
    public CalculateInstallmentDtoValidator()
    {
        RuleFor(x => x.Plafon)
            .GreaterThan(0).WithMessage("Plafon harus lebih besar dari 0.");

        RuleFor(x => x.Bunga)
            .InclusiveBetween(0, 100).WithMessage("Bunga harus antara 0% dan 100%.");

        RuleFor(x => x.Tenor)
            .GreaterThan(0).WithMessage("Tenor harus lebih besar dari 0.")
            .LessThanOrEqualTo(360).WithMessage("Tenor tidak boleh lebih dari 360 bulan (30 tahun).");
    }
}