using LoanManagement.API.DTOs.Calculations;
using LoanManagement.API.Services;

namespace LoanManagement.Tests.Services;

public class InstallmentCalculatorServiceTests
{
    private readonly InstallmentCalculatorService _calculator;

    public InstallmentCalculatorServiceTests()
    {
        _calculator = new InstallmentCalculatorService();
    }

    /// TEST CASE 1: Perhitungan angsuran dengan data normal
    [Fact]
    public void Calculate_WithValidData_ReturnsCorrectInstallment()
    {
        // ARRANGE
        var input = new CalculateInstallmentDto
        {
            Plafon = 10000000,
            Bunga = 12,
            Tenor = 24
        };

        // ACT
        var result = _calculator.Calculate(input);

        // ASSERT (Standard xUnit)
        Assert.Equal(24, result.Breakdown.Count);
        Assert.True(result.AngsuranPerBulan > 0);
        Assert.True(result.TotalBunga > 0);
        Assert.Equal(10000000, result.Plafon);
    }

    /// TEST CASE 2: Perhitungan dengan bunga 0% (edge case)
    [Fact]
    public void Calculate_WithZeroInterest_ReturnsCorrectInstallment()
    {
        // ARRANGE
        var input = new CalculateInstallmentDto
        {
            Plafon = 12000000,
            Bunga = 0,
            Tenor = 12
        };

        // ACT
        var result = _calculator.Calculate(input);

        // ASSERT
        var expectedInstallment = 12000000 / 12; // 1.000.000
        Assert.Equal(expectedInstallment, result.AngsuranPerBulan);
        Assert.Equal(0, result.TotalBunga);
        Assert.Equal(12, result.Breakdown.Count);
    }

    /// TEST CASE 3: Verifikasi sisa pinjaman akhir = 0
    [Fact]
    public void Calculate_FinalMonth_RemainingBalanceIsZero()
    {
        // ARRANGE
        var input = new CalculateInstallmentDto
        {
            Plafon = 24000000,
            Bunga = 12,
            Tenor = 12
        };

        // ACT
        var result = _calculator.Calculate(input);

        // ASSERT
        var lastMonth = result.Breakdown.Last();
        Assert.Equal(12, lastMonth.Bulan);
        Assert.Equal(0, lastMonth.SisaPinjaman);
    }

}