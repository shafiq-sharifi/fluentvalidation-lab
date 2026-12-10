using ValidationLab.App;

// Huvudmeny för samtliga övningar.
while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== FluentValidation Lab ===");
    Console.WriteLine("1. Medlemsregistrering");
    Console.WriteLine("2. Kontoregistrering");
    Console.WriteLine("3. Personnummervalidering");
    Console.WriteLine("4. Validera webbutiksorder");
    Console.WriteLine("5. Bibliotekssystem");
    Console.WriteLine("0. Avsluta");
    Console.Write("Välj ett alternativ: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            MemberRegistration.Run();
            break;

        case "2":
            AccountRegistration.Run();
            break;

        case "3":
            PersonRegistration.Run();
            break;

        case "4":
            OrderRegistration.Run();
            break;

        case "5":
            LibraryRegistration.Run();
            break;

        case "0":
            Console.WriteLine("Programmet avslutas.");
            return;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ogiltigt val. Försök igen.");
            Console.ResetColor();
            break;
    }
}