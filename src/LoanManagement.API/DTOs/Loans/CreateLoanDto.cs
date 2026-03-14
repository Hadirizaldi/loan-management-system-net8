namespace LoanManagement.API.DTOs.Loans;

public class CreateLoanDto
{
    public decimal Plafon { get; set; }
    public decimal Bunga { get; set; }
    public int Tenor { get; set; }
}