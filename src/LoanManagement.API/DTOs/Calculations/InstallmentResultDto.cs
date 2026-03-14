namespace LoanManagement.API.DTOs.Calculations;

public class InstallmentResultDto
{
    public decimal Plafon { get; set; }
    public decimal BungaPerTahun { get; set; }
    public decimal BungaPerBulan { get; set; }
    public int Tenor { get; set; }
    public decimal AngsuranPerBulan { get; set; }
    public decimal TotalBunga { get; set; }
    public decimal TotalPembayaran { get; set; }
    public List<InstallmentBreakdownDto> Breakdown { get; set; } =  new();
}

public class InstallmentBreakdownDto
{
    public int Bulan { get; set; }
    public decimal Angsuran { get; set; }
    public decimal Pokok { get; set; }
    public decimal Bunga { get; set; }
    public decimal SisaPinjaman { get; set; }
}