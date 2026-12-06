using FluentValidation;
using System.Globalization;
using System.Text.RegularExpressions;
namespace ValidationLab.Core.Exercise3;

// Klassen innehåller egna valideringsregler för svenska personnummer.
public static class SwedishRules
{
    // Kontrollerar personnumrets kontrollsiffra med Luhn-algoritmen.
    public static bool IsValidLuhn(string digits)
    {
        if (digits.Length != 10 ||
            digits.Any(c => c < '0' || c > '9'))
        {
            return false;
        }

        int sum = 0;

        for (int i = 0; i < digits.Length; i++)
        {
            int number = digits[i] - '0';

            if (i % 2 == 0)
            {
                number *= 2;
            }

            if (number > 9)
            {
                number -= 9;
            }

            sum += number;
        }

        return sum % 10 == 0;
    }
   // Kontrollerar personnumrets format med eller utan - och +.
public static bool HasValidFormat(string pnr)
{
    if (string.IsNullOrWhiteSpace(pnr))
    {
        return false;
    }

    return Regex.IsMatch(pnr,
        @"\A(?:[0-9]{6}|[0-9]{8})[-+]?[0-9]{4}\z");
}
// Normaliserar personnumret till tio siffror.
public static string NormalizePnr(string pnr)
{
    string digits = pnr.Replace("-", "").Replace("+", "");

    if (digits.Length == 12)
    {
        digits = digits.Substring(2);
    }

    return digits;
}
// Kontrollerar födelsedatum och hanterar sekelskifte.
public static bool HasValidDate(string pnr)
{
    if (!HasValidFormat(pnr))
    {
        return false;
    }

    string digits = pnr.Replace("-", "").Replace("+", "");

    string date;

    if (digits.Length == 12)
    {
        date = digits.Substring(0, 8);
    }
    else
    {
        int year = int.Parse(digits.Substring(0, 2));
        int currentYear = DateTime.Today.Year;

        int fullYear = (currentYear / 100) * 100 + year;

        if (fullYear > currentYear)
        {
            fullYear -= 100;
        }

        if (pnr.Contains("+"))
        {
            fullYear -= 100;
        }

        date = fullYear.ToString("D4") + digits.Substring(2, 4);
    }

    if (!DateTime.TryParseExact(
    date,
    "yyyyMMdd",
    CultureInfo.InvariantCulture,
    DateTimeStyles.None,
    out DateTime birthDate))
{
    return false;
}

if (birthDate > DateTime.Today)
{
    return false;
}

// Plustecken används från året då personen fyller 100 år.
if (pnr.Contains("+") &&
    DateTime.Today.Year - birthDate.Year < 100)
{
    return false;
}

return true;
}
// Kontrollerar personnumrets format, födelsedatum och kontrollsiffra.
public static bool IsValidPersonnummer(string pnr)
{
    return HasValidFormat(pnr)
        && HasValidDate(pnr)
        && IsValidLuhn(NormalizePnr(pnr));
}
}