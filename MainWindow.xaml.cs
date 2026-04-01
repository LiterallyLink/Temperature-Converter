using System.Windows;
using TemperatureConverter.Models;
using TemperatureConverter.Services;

namespace TemperatureConverter;

/// <summary>
/// Primary application window responsible for temperature conversion UI.
/// Delegates conversion logic to <see cref="TemperatureConversionService"/>.
/// </summary>
public partial class MainWindow : Window
{
    private readonly TemperatureConversionService _conversionService = new();
    private bool _isLoaded;

    public MainWindow()
    {
        InitializeComponent();
        PopulateUnits();
    }

    /// <summary>
    /// Populates both unit combo boxes and sets sensible defaults (Celsius → Fahrenheit).
    /// </summary>
    private void PopulateUnits()
    {
        var units = TemperatureConversionService.SupportedUnits;
        FromCombo.ItemsSource = units;
        ToCombo.ItemsSource = units;

        FromCombo.SelectedIndex = 0; // Celsius
        ToCombo.SelectedIndex = 1;   // Fahrenheit

        _isLoaded = true;
        ConvertTemperature();
    }

    private void OnInputChanged(object sender, EventArgs e)
    {
        if (_isLoaded)
            ConvertTemperature();
    }

    private void OnSwapClicked(object sender, RoutedEventArgs e)
    {
        if (!_isLoaded) return;
        (FromCombo.SelectedIndex, ToCombo.SelectedIndex) = (ToCombo.SelectedIndex, FromCombo.SelectedIndex);
    }

    /// <summary>
    /// Performs the conversion and updates the result and formula displays.
    /// </summary>
    private void ConvertTemperature()
    {
        if (FromCombo.SelectedItem is not TemperatureUnit from || ToCombo.SelectedItem is not TemperatureUnit to)
            return;

        if (!double.TryParse(ValueBox.Text.Trim(), out double value))
        {
            ResultText.Text = "Enter a valid number";
            FormulaText.Text = "";
            return;
        }

        double result = _conversionService.Convert(value, from, to);
        ResultText.Text = $"{value:G10} {from.Abbreviation} = {result:G10} {to.Abbreviation}";
        FormulaText.Text = GetFormulaHint(from, to);
    }

    /// <summary>
    /// Returns a human-readable formula string for the given unit pair.
    /// </summary>
    private static string GetFormulaHint(TemperatureUnit from, TemperatureUnit to) => (from.Name, to.Name) switch
    {
        ("Celsius", "Fahrenheit")    => "Formula: °F = °C × 9/5 + 32",
        ("Fahrenheit", "Celsius")    => "Formula: °C = (°F − 32) × 5/9",
        ("Celsius", "Kelvin")        => "Formula: K = °C + 273.15",
        ("Kelvin", "Celsius")        => "Formula: °C = K − 273.15",
        ("Fahrenheit", "Kelvin")     => "Formula: K = (°F − 32) × 5/9 + 273.15",
        ("Kelvin", "Fahrenheit")     => "Formula: °F = (K − 273.15) × 9/5 + 32",
        ("Celsius", "Rankine")       => "Formula: °R = (°C + 273.15) × 9/5",
        ("Rankine", "Celsius")       => "Formula: °C = (°R − 491.67) × 5/9",
        ("Fahrenheit", "Rankine")    => "Formula: °R = °F + 459.67",
        ("Rankine", "Fahrenheit")    => "Formula: °F = °R − 459.67",
        ("Kelvin", "Rankine")        => "Formula: °R = K × 9/5",
        ("Rankine", "Kelvin")        => "Formula: K = °R × 5/9",
        _ => ""
    };
}
