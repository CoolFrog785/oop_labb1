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

    // Funktioner för att validering utöver dataformat på input. Via GetUserInput.
    private static bool WindUnitUserInputValidator(int x) => x > 0 && x <= WindUnits.Length;
    private static bool MenuOptionUserInputValidator(int x) => x > 0 && x <= 2;
    private static bool YesNoUserInputValidator(char c)
    {
        return char.ToUpper(c, CultureInfo.InvariantCulture) switch
        {
            'Y' or 'N' => true,
            _ => false
        };
    }

    // Overload
    private static T GetUserInput<T>(string? prompt = "Ange värde: ") where T : IParsable<T>
    {
        return GetUserInput<T>(prompt, null);
    }

    // Generisk inhämtningsmetod, predikatet tillåter en att styra vad som räknas som giltigt input.
    // GetUserInput loopar med felmeddelande tills användaren anger inmatning i rätt format.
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
                    // Om predicate är null, eller om predicate.Invoke(value) returnerar true.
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
                Console.Write("\e[0m"); // Rensar all formattering satt i koden ovan.
            }
        }

        throw new TheUserIsBeingDifficultException();
    }

    private static string WctClassify(double wct)
    {
        if (wct > -25)
        {
            return "Kallt";
        }
        else if (wct <= -25 && wct >= -35)
        {
            return "Mycket kallt";
        }
        else if (wct < -35 && wct >= -60)
        {
            return "Risk för frostskada";
        }
        else // < -60
        {
            return "Stor risk för frostskada";
        }
    }

    // Räknar ut wind chill med slutliga värden.
    private static double CalculateWindChill(double temperature, double windSpeed)
    {
        double c = Math.Pow(windSpeed, 0.16);
        double wct =  13.12 + 0.6215 * temperature - 11.37 * c + 0.3965 * temperature * c;
        return wct;
    }

    private static void WindChillCalculationFeature()
    {
        // Bygger sträng med enhetsalternativen för vindhastighet för prompt.
        var unitOptions = "\n";
        for (var i = 0; i < WindUnits.Length; i++)
        {
            unitOptions += $"{i+1}: {WindUnits[i].Descriptor}\n";
        }

        bool exitFeature = false;
        while (!exitFeature)
        {
            //// Vi börjar be användaren om värden.
            double temperature = GetUserInput<double>("Ange temperatur i \u00b0C: ");

            // DEBUG: Raden nedan "WindUnit windUnit = ..." t.o.m "windSpeed = Math.Abs..."
            // Inmatade värden innan breakpoint:
            // 1 Startmeny: 1 för att börja beräkna
            // 2 Temperature: 20
            //
            // Vid val av enhet angavs m/s för att se så omvandlingen gick rätt till.
            // Till vindhastighet angavs 15. Om omvandlingen gick rätt så ska windSpeed vara lika med 54 (15 * 3.6)
            // windUnit ska även vara en struct som innehåller string "m/s" och double 3.6.
            //
            // Reflektion: Såg att omvandlingen sker rätt. Testade även med km/h som enhet, och då var windSpeed 15 (ingen skillnad),
            // och windUnit innehöll string "km/h" och double 1.0. Vilket är korrekt.
            WindUnit windUnit = WindUnits[GetUserInput<int>( $"Vilken enhet vill du ange vindhastighet i? {unitOptions}Ange: ", WindUnitUserInputValidator) - 1];

            // Vi multiplicerar med en faktor som omvandlar värdet till km/h. km/h har faktor 1. m/s har faktor 3.6.
            double windSpeed = GetUserInput<double>($"Ange vindhastighet ({windUnit.Descriptor}): ") * windUnit.FactorOfSi;
            windSpeed = Math.Abs(windSpeed); // Utifall någon skriver minus. Riktning på vinden spelar ingen roll.

            //// Vi beräknar och klassificerar.
            double windChill = CalculateWindChill(temperature, windSpeed);
            string wctLabel = WctClassify(windChill);

            //// Printar resultat.
            Console.WriteLine($"\nWind Chill-temperaturen är: \e[4m{windChill.ToString("F1", CultureInfo.InvariantCulture)}\e[0m");
            Console.WriteLine($"Kylan är klassificerad med bemärkningen: \e[4m{wctLabel}\e[0m");

            //// Frågar om användaren vill fortsätta mata in fler värden.
            char again = GetUserInput<char>("\nVill du beräkna flera värden? (y/n): ", YesNoUserInputValidator);
            switch (char.ToUpper(again, CultureInfo.InvariantCulture))
            {
                case 'N':
                    exitFeature = true;
                    Console.WriteLine("\n\e[38;2;128;128;128mDu valde att återgå till föregående meny!\e[0m");
                break;
                case 'Y':
                    Console.WriteLine("\n\e[38;2;255;140;0m--- Ny inmatning\e[0m");
                    break;
                default:
                    throw new InvalidDataException();
            }

            // Mer logik om man så vill.
        }
    }

    private static void Main()
    {

        // WCT = 13.12 + 0.6215 * T - 11.37 * V^0.16 + 0.3965 * T * V^0.16

        // Här tar vi menyval och routar vidare med ett switch-statement.
        bool exitApplication = false;
        while (!exitApplication)
        {
            // "\e[38;2;[0-255];[0-255];[0-255];m..." är ANSI-kod för att sätta textfärg med RGB.
            // "\e[0m" är ANSI-kod för att rensa formattering.
            Console.WriteLine($"\e[38;2;255;140;0m=== CHILL-KALKYLATOR ===\e[0m");
            Console.WriteLine($"\e[38;2;128;128;128m(CTRL-C) För att avbryta när du vill\e[0m");

            // GetUserInput loopar med felmeddelande tills användaren anger inmatning i rätt format.
            int menuSelection = GetUserInput<int>("Välj alternativ\n1: Beräkna Wind chill-faktor\n2: Avsluta\nAnge: ", MenuOptionUserInputValidator);
            switch (menuSelection)
            {
                case 1:
                    WindChillCalculationFeature();
                    break;
                case 2:
                    Console.WriteLine($"\e[38;2;255;0;0mDu valde att avsluta.\e[0m");
                    exitApplication = true;
                    break;
            }

            // Mer logik om man så vill.
        }

        // Cleanup
    }
}
