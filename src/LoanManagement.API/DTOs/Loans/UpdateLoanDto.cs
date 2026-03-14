namespace LoanManagement.API.DTOs.Loans;

public class UpdateLoanDto
{
    public decimal? Plafon { get; set; }
    public decimal? Bunga { get; set; }
    public int? Tenor { get; set; }
    public decimal? Angsuran { get; set; }
}