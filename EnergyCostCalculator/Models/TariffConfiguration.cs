namespace EnergyCostCalculator.Models;

public class TariffConfiguration
{
    public string CountryCode { get; set; } = string.Empty;

    public EnergyType EnergyType { get; set; }

    public decimal PricePerKwh { get; set; }

    public string Currency { get; set; } = string.Empty;
}