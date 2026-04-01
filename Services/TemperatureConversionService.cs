using TemperatureConverter.Models;

namespace TemperatureConverter.Services;

/// <summary>
/// Provides temperature conversion between all supported scales.
/// Conversions route through Celsius as the intermediate unit.
/// </summary>
public class TemperatureConversionService
{
    public static readonly TemperatureUnit[] SupportedUnits =
    [
        new() { Name = "Celsius",    Abbreviation = "°C" },
        new() { Name = "Fahrenheit", Abbreviation = "°F" },
        new() { Name = "Kelvin",     Abbreviation = "K"  },
        new() { Name = "Rankine",    Abbreviation = "°R" },
    ];

    /// <summary>
    /// Converts a temperature value from one unit to another.
    /// </summary>
    public double Convert(double value, TemperatureUnit from, TemperatureUnit to)
    {
        if (from == to)
            return value;

        double celsius = ToCelsius(value, from);
        return FromCelsius(celsius, to);
    }

    /// <summary>
    /// Converts a value from the given unit to Celsius.
    /// </summary>
    private static double ToCelsius(double value, TemperatureUnit unit) => unit.Name switch
    {
        "Celsius"    => value,
        "Fahrenheit" => (value - 32) * 5.0 / 9.0,
        "Kelvin"     => value - 273.15,
        "Rankine"    => (value - 491.67) * 5.0 / 9.0,
        _ => throw new ArgumentException($"Unknown temperature unit: {unit.Name}")
    };

    /// <summary>
    /// Converts a Celsius value to the given unit.
    /// </summary>
    private static double FromCelsius(double celsius, TemperatureUnit unit) => unit.Name switch
    {
        "Celsius"    => celsius,
        "Fahrenheit" => celsius * 9.0 / 5.0 + 32,
        "Kelvin"     => celsius + 273.15,
        "Rankine"    => (celsius + 273.15) * 9.0 / 5.0,
        _ => throw new ArgumentException($"Unknown temperature unit: {unit.Name}")
    };
}
