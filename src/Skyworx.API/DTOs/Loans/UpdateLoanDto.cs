using System.ComponentModel.DataAnnotations;

namespace Skyworx.API.DTOs.Loans;

public class UpdateLoanDto
{
    [Range(0.01, double.MaxValue, ErrorMessage = "Plafon tidak boleh negatif atau nol")]
    public decimal? Plafon { get; set; }

    [Range(0, 100, ErrorMessage = "Bunga harus antara 0-100%")]
    public decimal? Bunga { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Tenor tidak boleh negatif atau nol")]
    public int? Tenor { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Angsuran tidak boleh negatif atau nol")]
    public decimal? Angsuran { get; set; }
}