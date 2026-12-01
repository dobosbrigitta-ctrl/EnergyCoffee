using EnergyCostCalculator.Models;

namespace EnergyCostCalculator.DTOs;

public class CalculateCostResponse
{
    public string CountryCode { get; set; } = string.Empty;

    public EnergyType EnergyType { get; set; }

    public decimal ConsumptionKwh { get; set; }

    public decimal PricePerKwh { get; set; }

    public decimal TotalCost { get; set; }

    public string Currency { get; set; } = string.Empty;
}