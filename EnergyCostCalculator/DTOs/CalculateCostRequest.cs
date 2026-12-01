using EnergyCostCalculator.Models;
using System.ComponentModel.DataAnnotations;

namespace EnergyCostCalculator.DTOs;

public class CalculateCostRequest
{
    [Range(typeof(decimal), "0.000001", "1000000000", ParseLimitsInInvariantCulture = true)]
    public decimal ConsumptionKwh { get; set; }

    [Required]
    [RegularExpression("^[A-Z]{2}$")]
    public string CountryCode { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(EnergyType))]
    public EnergyType? EnergyType { get; set; }
}