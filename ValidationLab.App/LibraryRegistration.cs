using FluentValidation;
using Spectre.Console;
using ValidationLab.Core.Exercise5;

namespace ValidationLab.App;

public static class LibraryRegistration
{
    private static readonly Library _library = new();

    public static void Run()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Bibliotekssystem[/]")
                    .AddChoices(
                        "Lägg till bok",
                        "Registrera medlem",
                        "Visa alla böcker",
                        "Visa alla medlemmar",
                        "Tillbaka"));

            try
            {
                switch (choice)
                {
                    case "Lägg till bok":
                        AddBook();
                        break;

                    case "Registrera medlem":
                        AddMember();
                        break;

                    case "Visa alla böcker":
                        ShowBooks();
                        break;

                    case "Visa alla medlemmar":
                        ShowMembers();
                        break;

                    case "Tillbaka":
                        return;
                }
            }
            catch (ValidationException ex)
            {
                AnsiConsole.MarkupLine(
                    "[red]Valideringen misslyckades:[/]");

                foreach (var error in ex.Errors)
                {
                    AnsiConsole.MarkupLine(
                        $"[red]{Markup.Escape(error.ErrorMessage)}[/]");
                }
            }
        }
    }

    private static void AddBook()
    {
        var book = new Book
        {
            Title = AnsiConsole.Ask<string>("Titel:"),
            Author = AnsiConsole.Ask<string>("Författare:"),
            Year = AnsiConsole.Ask<int>("Utgivningsår:"),
            ISBN = AnsiConsole.Ask<string>("ISBN:")
        };

        _library.AddBook(book);

        AnsiConsole.MarkupLine("[green]Boken har lagts till![/]");
    }

    private static void AddMember()
    {
        var member = new Member
        {
            FirstName = AnsiConsole.Ask<string>("Förnamn:"),
            LastName = AnsiConsole.Ask<string>("Efternamn:"),
            Email = AnsiConsole.Ask<string>("E-post:"),
            PhoneNumber = AnsiConsole.Ask<string>("Telefonnummer:"),
            PostalCode = AnsiConsole.Ask<string>("Postnummer:")
        };

        _library.AddMember(member);

        AnsiConsole.MarkupLine("[green]Medlemmen har registrerats![/]");
    }

    private static void ShowBooks()
    {
        foreach (var book in _library.Books)
        {
            AnsiConsole.WriteLine(
                $"{book.Title} - {book.Author} - {book.Year} - {book.ISBN}");
        }
    }

    private static void ShowMembers()
    {
        foreach (var member in _library.Members)
        {
            AnsiConsole.WriteLine(
                $"{member.FirstName} {member.LastName} - {member.Email}");
        }
    }
}