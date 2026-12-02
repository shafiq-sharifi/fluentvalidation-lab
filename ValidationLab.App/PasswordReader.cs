namespace ValidationLab.App;

// Läser in lösenord utan att visa tecknen.
public static class PasswordReader
{
    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);

        string password = "";

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            // Avslutar inmatningen när användaren trycker Enter.
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }

            // Tar bort senaste tecknet med Backspace.
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
    }
}