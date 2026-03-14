using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Skyworx.API.DTOs.Calculations;
using Skyworx.API.DTOs.Common;
using Skyworx.API.Services;

namespace Skyworx.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CalculationController : ControllerBase
{
    private readonly InstallmentCalculatorService _calculator;
    private readonly ILogger<CalculationController> _logger;

    public CalculationController(
        InstallmentCalculatorService calculator,
        ILogger<CalculationController> logger)
    {
        _calculator = calculator;
        _logger = logger;
    }

    [HttpPost("calculate-installment")]
    public ActionResult<InstallmentResultDto> CalculateInstallment([FromBody] CalculateInstallmentDto dto)
    {
        var result = _calculator.Calculate(dto);

        _logger.LogInformation(
            "Calculation: Plafon={Plafon}, Bunga={Bunga}%, Tenor={Tenor}, Angsuran={Angsuran}",
            dto.Plafon, 
            dto.Bunga, 
            dto.Tenor, 
            result.AngsuranPerBulan);

        return Ok(ApiResponse<InstallmentResultDto>.Ok(result, "Installment calculated successfully"));
    }
}