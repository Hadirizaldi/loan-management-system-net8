using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Skyworx.API.Data;
using Skyworx.API.DTOs.Calculations;
using Skyworx.API.DTOs.Loans;
using Skyworx.API.Models;
using Skyworx.API.Services;


namespace Skyworx.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoanController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<LoanController> _logger;
    private readonly InstallmentCalculatorService _calculator;

    public LoanController(
        AppDbContext context,
        InstallmentCalculatorService calculator,
        ILogger<LoanController> logger)
    {
        _context = context;
        _calculator = calculator;
        _logger = logger;

    }

    [HttpPost]
    public async Task<ActionResult<LoanResponseDto>> CreateLoan([FromBody] CreateLoanDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var calculation = _calculator.Calculate(new CalculateInstallmentDto
        {
            Plafon = dto.Plafon,
            Bunga = dto.Bunga,
            Tenor = dto.Tenor
        });

        var loan = new LoanApplication
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Plafon = dto.Plafon,
            Bunga = dto.Bunga,
            Tenor = dto.Tenor,
            Angsuran = calculation.AngsuranPerBulan,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LoanApplications.Add(loan);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Loan created: {Id} with Angsuran {Angsuran}", 
            loan.Id, loan.Angsuran);

        return CreatedAtAction(
            nameof(GetLoanById),
            new { id = loan.Id },
            MapToResponseDto(loan));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanResponseDto>>> GetAllLoans()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var loans = await _context.LoanApplications
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return Ok(loans.Select(MapToResponseDto));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanResponseDto>> GetLoanById(Guid id)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
            return NotFound(new { message = "Loan tidak ditemukan" });

        return Ok(MapToResponseDto(loan));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<LoanResponseDto>> UpdateLoan(Guid id, [FromBody] UpdateLoanDto dto)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
        {
            return NotFound(new { message = "Pengajuan kredit tidak ditemukan" });
        }

        bool perluHitungUlang = false;

        if (dto.Plafon.HasValue) 
        { 
            loan.Plafon = dto.Plafon.Value; 
            perluHitungUlang = true; 
        }
        if (dto.Bunga.HasValue) 
        { 
            loan.Bunga = dto.Bunga.Value; 
            perluHitungUlang = true; 
        }
        if (dto.Tenor.HasValue) 
        { 
            loan.Tenor = dto.Tenor.Value; 
            perluHitungUlang = true; 
        }

        if (perluHitungUlang)
        {
            var calculation = _calculator.Calculate(new CalculateInstallmentDto
            {
                Plafon = loan.Plafon,
                Bunga = loan.Bunga,
                Tenor = loan.Tenor
            });
            loan.Angsuran = calculation.AngsuranPerBulan;
        }

        loan.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Loan updated: {Id}", id);

        return Ok(MapToResponseDto(loan));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteLoan(Guid id)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
        {
            return NotFound(new { message = "Pengajuan kredit tidak ditemukan" });
        }

        _context.LoanApplications.Remove(loan);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Loan deleted: {Id}", id);

        return NoContent();
    }

    private static LoanResponseDto MapToResponseDto(LoanApplication loan)
    {
        return new LoanResponseDto
        {
            Id = loan.Id,
            Plafon = loan.Plafon,
            Bunga = loan.Bunga,
            Tenor = loan.Tenor,
            Angsuran = loan.Angsuran,
            CreatedAt = loan.CreatedAt,
            UpdatedAt = loan.UpdatedAt
        };
    }
}