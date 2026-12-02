using FluentValidation;
using ValidationLab.Core.Exercise1;

namespace ValidationLab.App;

// Hanterar medlemsregistrering för övning 1.
public static class MemberRegistration
{
    public static void Run()
    {
        var validator = new MemberValidator();
        var member = new Member();

        Console.WriteLine("=== Medlemsregistrering ===");

        // Läser in och validerar varje egenskap separat.
        ValidateField("Förnamn: ", nameof(Member.FirstName),
            value => member.FirstName = value);

        ValidateField("Efternamn: ", nameof(Member.LastName),
            value => member.LastName = value);

        ValidateField("E-post: ", nameof(Member.Email),
            value => member.Email = value);

        ValidateField("Telefonnummer: ", nameof(Member.PhoneNumber),
            value => member.PhoneNumber = value);

        ValidateField("Postnummer: ", nameof(Member.PostalCode),
            value => member.PostalCode = value);

        ValidateField("Medlemskap (1 = Bas, 2 = Premium, 3 = Student): ",
            nameof(Member.MembershipType),
            value => member.MembershipType =
                (MembershipType)(int.TryParse(value, out var type) ? type : 0));

        ValidateField("Ålder: ", nameof(Member.Age),
            value => member.Age =
                int.TryParse(value, out var age) ? age : 0);

        // Visar att registreringen lyckades.
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Välkommen, {member.FirstName}!");
        Console.WriteLine("Registreringen lyckades!");
        Console.ResetColor();

        // Validerar ett fält i taget.
        void ValidateField(string prompt, string propertyName,
            Action<string> setValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                setValue(input);

                var result = validator.Validate(member,
                    options => options.IncludeProperties(propertyName));

                if (result.IsValid)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;

                foreach (var error in result.Errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                Console.ResetColor();
            }
        }
    }
}