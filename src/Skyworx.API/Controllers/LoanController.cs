using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Skyworx.API.Data;
using Skyworx.API.DTOs.Loans;
using Skyworx.API.Models;

namespace Skyworx.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoanController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<LoanController> _logger;

    public LoanController(
        AppDbContext context,
        ILogger<LoanController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponseDto>> CreateLoan([FromBody] CreateLoanDto dto)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var loan = new LoanApplication
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Plafon = dto.Plafon,
            Bunga = dto.Bunga,
            Tenor = dto.Tenor,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LoanApplications.Add(loan);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Loan application created: {Id}", loan.Id);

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

        if (dto.Plafon.HasValue) loan.Plafon = dto.Plafon.Value;
        if (dto.Bunga.HasValue) loan.Bunga = dto.Bunga.Value;
        if (dto.Tenor.HasValue) loan.Tenor = dto.Tenor.Value;
        if (dto.Angsuran.HasValue) loan.Angsuran = dto.Angsuran.Value;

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