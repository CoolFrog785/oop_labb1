using System.Globalization;

namespace Labb1;

internal readonly struct WindUnit
{
    public string Descriptor { get; init; }
    public double FactorOfSi { get; init; }
}

public class TheUserIsBeingDifficultException(string? message = "You failed too many times.") : Exception(message);

internal abstract class Program
{
    // Konstanta värden
    private static readonly WindUnit[] WindUnits = [
        new()
        {
            Descriptor = "km/h",
            FactorOfSi = 1
        },
        new()
        {
            Descriptor = "m/s",
            FactorOfSi = 3.6
        }
    ];

    // Räknar ut wind chill med slutliga värden.
    private static double CalculateWindChill(double temperature, double windSpeed)
    {
        var c = Math.Pow(windSpeed, 0.16);
        return 13.12 + 0.6215 * temperature - 11.37 * c + 0.3965 * temperature * c;
    }

    private static T GetUserInput<T>(string? prompt = "Input value: ") where T : IParsable<T>
    {
        return GetUserInput<T>(prompt, null);
    }
    
    // Generisk inhämtningsmetod, predikatet tillåter en att styra vad som räknas som giltigt input.
    private static T GetUserInput<T>(string? prompt, Predicate<T>? predicate) where T : IParsable<T>
    {
        for (var i = 0; i < 50; i++) // Upper bound.
        {
            try
            {
                if (!string.IsNullOrEmpty(prompt))
                {
                    Console.Write($"{prompt}\e[38;2;0;255;0m");
                }

                if (T.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out var value))
                {
                    if (predicate is null || predicate.Invoke(value))
                    {
                        return value;
                    }
                }

                Console.WriteLine(
                    $"\e[38;2;255;0;0mError\e[0m: Misslyckades att tolka inmatning. Vänligen Kolla om du frågas efter en siffra eller text.");
            }
            finally
            {
                Console.Write("\e[0m");
            }
        }

        throw new TheUserIsBeingDifficultException();
    }

    // x - 1 gör att 0 ger underflow vilket hanteras korrekt här.
    private static bool WindUnitValidator(uint x) => x - 1 < WindUnits.Length;
    
    private static void Main()
    {
        var unitOptions = "\n";
        for (var i = 0; i < WindUnits.Length; i++)
        {
            unitOptions += $"{i+1}: {WindUnits[i].Descriptor}\n";
        }
        // WCT = 13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16
        
        // TODO: Switch-statement for the menu options.
        // TODO: Fix the output format, explanation texts.
        // TODO: If-else for classification.

        Console.WriteLine("\e[38;2;255;140;0m=== CHILL-KALKYLATOR ===\e[0m");
        Console.WriteLine("\e[38;2;128;128;128m(CTRL-C) För att avbryta när du vill\e[0m");
        
        // Ber användaren om temperaturen. Se GetUserInput.
        var temperature = GetUserInput<double>("Ange temperatur i \u00b0C: ");

        // Ber användaren om enheten för vind. Här validerar vi att giltigt alternativ valts med predikatet WindUnitValidator.
        var windUnit = WindUnits[GetUserInput<uint>( $"Vilken enhet vill du ange vindhastighet i? {unitOptions}Ange: ", WindUnitValidator) - 1];

        // Ber användaren om vindhastigheten i den valda enheten. Sen multiplicerar vi med en slags "växlingskurs".
        var windSpeed = GetUserInput<double>($"Wind Speed ({windUnit.Descriptor}): ") * windUnit.FactorOfSi;
        
        // Vi bryr oss inte om riktning på vinden.
        windSpeed = Math.Abs(windSpeed);

        var windChill = CalculateWindChill(temperature, windSpeed);
        
        Console.WriteLine($"The wind chill is: {windChill}");
    }
}