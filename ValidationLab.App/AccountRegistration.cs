using ValidationLab.Core.Exercise2;

namespace ValidationLab.App;

// Hanterar registrering av användarkonton.
public static class AccountRegistration
{
    public static void Run()
    {
        var validator = new AccountValidator();

        Console.WriteLine("=== Skapa konto ===");

        while (true)
        {
            Console.Write("Användarnamn: ");
            string username = Console.ReadLine() ?? "";

            var account = new Account
            {
                Username = username,
                Password = PasswordReader.ReadPassword("Lösenord: "),
                ConfirmPassword = PasswordReader.ReadPassword("Bekräfta lösenord: ")
            };

            var result = validator.Validate(account);

            if (result.IsValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Kontot har skapats!");
                Console.ResetColor();
                break;
            }

            // Visar felmeddelanden utan att visa lösenordet.
            Console.ForegroundColor = ConsoleColor.Red;

            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }

            Console.ResetColor();
            Console.WriteLine("Försök igen.");
            Console.WriteLine();
        }
    }
}