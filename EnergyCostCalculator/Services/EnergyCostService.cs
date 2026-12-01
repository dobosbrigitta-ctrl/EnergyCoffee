using EnergyCostCalculator.Models;
using EnergyCostCalculator.Interfaces;

namespace EnergyCostCalculator.Services;

public class EnergyCostService
{
    private readonly ITariffProvider _tariffProvider;

    public EnergyCostService(ITariffProvider tariffProvider)
    {
        _tariffProvider = tariffProvider;
    }

    public EnergyCostResponse Calculate(
        string countryCode,
        EnergyType energyType,
        decimal consumptionKwh)
    {
        var tariff = _tariffProvider.GetTariff(countryCode, energyType);

        if (tariff is null)
{
            throw new InvalidOperationException(
                 $"No tariff found for country {countryCode} and energy type {energyType}.");
}

        return new EnergyCostResponse
        {
            CountryCode = countryCode,
            ConsumptionKwh = consumptionKwh,
            PricePerKwh = tariff.PricePerKwh,
            TotalCost = consumptionKwh * tariff.PricePerKwh,
            Currency = tariff.Currency
        };
    }
}