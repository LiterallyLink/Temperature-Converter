namespace TemperatureConverter.Models;

/// <summary>
/// Represents a temperature scale with its display name and abbreviation.
/// </summary>
public class TemperatureUnit
{
    public required string Name { get; init; }
    public required string Abbreviation { get; init; }

    public override string ToString() => $"{Name} ({Abbreviation})";
}
