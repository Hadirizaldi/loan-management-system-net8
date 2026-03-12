using System.ComponentModel.DataAnnotations;

namespace Skyworx.API.DTOs.Loans;

public class CreateLoanDto
{
    [Required(ErrorMessage = "Plafon wajib diisi")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Plafon tidak boleh negatif atau nol")]
    public decimal Plafon { get; set; }

    [Required(ErrorMessage = "Bunga wajib diisi")]
    [Range(0, 100, ErrorMessage = "Bunga harus antara 0-100%")]
    public decimal Bunga { get; set; }

    [Required(ErrorMessage = "Tenor wajib diisi")]
    [Range(1, int.MaxValue, ErrorMessage = "Tenor tidak boleh negatif atau nol")]
    public int Tenor { get; set; }
}