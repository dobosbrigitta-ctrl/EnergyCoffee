using EnergyCostCalculator.Models;
using EnergyCostCalculator.Interfaces;

namespace EnergyCostCalculator.Providers;

public class TariffProvider : ITariffProvider
{
    private readonly List<TariffConfiguration> _tariffs =
    [
        new TariffConfiguration
        {
            CountryCode = "FI",
            EnergyType = EnergyType.Electricity,
            PricePerKwh = 0.12m,
            Currency = "EUR"
        },
        new TariffConfiguration
        {
            CountryCode = "NO",
            EnergyType = EnergyType.Electricity,
            PricePerKwh = 0.15m,
            Currency = "NOK"
        }
    ];

    public TariffConfiguration? GetTariff(
        string countryCode,
        EnergyType energyType)
    {
        return _tariffs.FirstOrDefault(t =>
            t.CountryCode == countryCode &&
            t.EnergyType == energyType);
    }
}