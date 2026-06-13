using UnitConversion.Interface;
using UnitConversion.Models;

namespace UnitConversion.Services;

public class ConversionService : IConversionService
{
    private readonly Dictionary<(string, string), Func<double, double>> _conversions =
        new()
        {
            { ("meter", "feet"), value => value * 3.28084 },
            { ("feet", "meter"), value => value / 3.28084 },

            { ("kg", "pound"), value => value * 2.20462 },
            { ("pound", "kg"), value => value / 2.20462 },

            { ("celsius", "fahrenheit"), value => (value * 9 / 5) + 32 },
            { ("fahrenheit", "celsius"), value => (value - 32) * 5 / 9 }
        };

    public ConversionResponse Convert(ConversionRequest request)
    {
        var from = request.FromUnit.ToLower();
        var to = request.ToUnit.ToLower();

        if (!_conversions.TryGetValue((from, to), out var conversion))
        {
            throw new ArgumentException(
                $"Conversion from {request.FromUnit} to {request.ToUnit} is not supported.");
        }

        var result = conversion(request.Value);

        return new ConversionResponse
        {
             OriginalValue = request.Value,
             FromUnit = request.FromUnit,
             ToUnit = request.ToUnit,
             ConvertedValue = Math.Round(result, 4),
             ConversionSummary = $"{request.Value} {request.FromUnit} = {Math.Round(result, 4)} {request.ToUnit}"
        };
    }
}