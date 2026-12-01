
using Microsoft.AspNetCore.Mvc;
using EnergyCostCalculator.DTOs;
using EnergyCostCalculator.Services;

namespace EnergyCostCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnergyCostController : ControllerBase
{
    private readonly EnergyCostService _energyCostService;

    public EnergyCostController(EnergyCostService energyCostService)
    {
        _energyCostService = energyCostService;
    }

    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] CalculateCostRequest request)
    {
        try
        {
            var response = _energyCostService.Calculate(
                request.CountryCode,
                request.EnergyType,
                request.ConsumptionKwh);

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

