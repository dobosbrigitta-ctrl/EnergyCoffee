
using EnergyCostCalculator.Models;

namespace EnergyCostCalculator.Interfaces;

public interface ITariffProvider
{
    TariffConfiguration? GetTariff(string countryCode, EnergyType energyType);
}
