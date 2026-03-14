using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoanManagement.API.Data;
using LoanManagement.API.DTOs.Calculations;
using LoanManagement.API.DTOs.Common;
using LoanManagement.API.DTOs.Loans;
using LoanManagement.API.Models;
using LoanManagement.API.Services;
using LoanManagement.API.Common;


namespace LoanManagement.API.Controllers;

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
            ApiResponse<LoanResponseDto>.Ok(MapToResponseDto(loan), "Loan created successfully", 201));
    }

    [HttpGet]
    public async Task<ActionResult> GetAllLoans([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var query = _context.LoanApplications
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => MapToResponseDto(l));

        var paginatedList = await PaginatedList<LoanResponseDto>.CreateAsync(query, page, pageSize);

        return Ok(ApiPaginatedResponse<LoanResponseDto>.Ok(
            paginatedList.Items,
            new PaginationMeta
            {
                CurrentPage = paginatedList.CurrentPage,
                PageSize = paginatedList.PageSize,
                TotalItems = paginatedList.TotalItems,
                TotalPages = paginatedList.TotalPages,
                HasNext = paginatedList.HasNext,
                HasPrevious = paginatedList.HasPrevious
            },
            "Loans retrieved successfully"));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanResponseDto>> GetLoanById(Guid id)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
            return NotFound(ApiResponse<object>.Fail("Loan not found", 404));

        return Ok(ApiResponse<LoanResponseDto>.Ok(MapToResponseDto(loan), "Loan retrieved successfully"));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<LoanResponseDto>> UpdateLoan(Guid id, [FromBody] UpdateLoanDto dto)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
        {
            return NotFound(ApiResponse<object>.Fail("Loan not found", 404));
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

        return Ok(ApiResponse<LoanResponseDto>.Ok(MapToResponseDto(loan), "Loan updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteLoan(Guid id)
    {
        var loan = await _context.LoanApplications.FindAsync(id);

        if (loan == null)
        {
            return NotFound(ApiResponse<object>.Fail("Loan not found", 404));
        }

        _context.LoanApplications.Remove(loan);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Loan deleted: {Id}", id);

        return Ok(ApiResponse<object>.Ok(null!, "Loan deleted successfully"));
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