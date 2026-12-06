using ValidationLab.Core.Exercise3;

namespace ValidationLab.App;

// Hanterar inmatning och validering av personnummer.
public static class PersonRegistration
{
    public static void Run()
    {
        Console.WriteLine();
        Console.WriteLine("=== Personnummervalidering ===");

        Console.Write("Ange personnummer: ");

        var person = new Person
        {
            Pnr = Console.ReadLine() ?? ""
        };

        var validator = new PersonValidator();
        var result = validator.Validate(person);

        if (result.IsValid)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Personnumret är giltigt.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;

            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }
        }

        Console.ResetColor();
    }
}