using Microsoft.EntityFrameworkCore;
using LoanManagement.API.Models;
using LoanManagement.API.Data;

namespace LoanManagement.API.Services;

public class LoanQueryService
{
    private readonly AppDbContext _context;

    public LoanQueryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LoanApplication?> GetLongestTenorHighestPlafonAsync()
    {
        var sql = @"
            SELECT * FROM pengajuan_kredit 
            WHERE tenor = (SELECT MAX(tenor) FROM pengajuan_kredit)
            AND plafon = (SELECT MAX(plafon) FROM pengajuan_kredit)
            LIMIT 1";

        return await _context.LoanApplications
            .FromSqlRaw(sql)
            .FirstOrDefaultAsync();
    }

    public async Task<decimal?> GetAverageBungaAsync()
    {
        return await _context.LoanApplications
            .AverageAsync(e => (decimal?)e.Bunga);
    }
}