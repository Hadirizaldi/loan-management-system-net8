
namespace LoanManagement.API.DTOs.Calculations;


public class CalculateInstallmentDto
{
    public decimal Plafon { get; set; }
    public decimal Bunga { get; set; }
    public int Tenor { get; set; }
}