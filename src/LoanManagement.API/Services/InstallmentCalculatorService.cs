using LoanManagement.API.DTOs.Calculations;

namespace LoanManagement.API.Services;

public class InstallmentCalculatorService
{
    public InstallmentResultDto Calculate(CalculateInstallmentDto dto)
    {
        var bungaPerBulan = (dto.Bunga / 100) / 12;

        decimal angsuranPerBulan;
        if (bungaPerBulan == 0 )
        {
            angsuranPerBulan = dto.Plafon / dto.Tenor;
        }
        else
        {
            var power = Math.Pow(1 + (double)bungaPerBulan, dto.Tenor);
            angsuranPerBulan = (dto.Plafon * (decimal)power * bungaPerBulan) / ((decimal)power - 1);
        }

        var totalPembayaran = angsuranPerBulan * dto.Tenor;
        var totalBunga = totalPembayaran - dto.Plafon;

        var breakdown = new List<InstallmentBreakdownDto>();
        var sisaPinjaman = dto.Plafon;

        for (int bulan = 1; bulan <= dto.Tenor; bulan++)
        {
            var bungaBulanIni = sisaPinjaman * bungaPerBulan;
            var pokokBulanIni = angsuranPerBulan - bungaBulanIni;

            sisaPinjaman -= pokokBulanIni;

            breakdown.Add(new InstallmentBreakdownDto
            {
                Bulan = bulan,
                Angsuran = RoundToSen(angsuranPerBulan),
                Pokok = RoundToSen(pokokBulanIni),
                Bunga = RoundToSen(bungaBulanIni),
                SisaPinjaman = RoundToSen(Math.Max(0, sisaPinjaman))
            });
        }

        return new InstallmentResultDto
        {
            Plafon = dto.Plafon,
            BungaPerTahun = dto.Bunga,
            BungaPerBulan = bungaPerBulan * 100,
            Tenor = dto.Tenor,
            AngsuranPerBulan = RoundToSen(angsuranPerBulan),
            TotalPembayaran = RoundToSen(totalPembayaran),
            TotalBunga = RoundToSen(totalBunga),
            Breakdown = breakdown
        };
    }

    private decimal RoundToSen(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}