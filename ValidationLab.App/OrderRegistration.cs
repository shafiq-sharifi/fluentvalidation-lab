using System.Text.Json;
using Spectre.Console;
using ValidationLab.Core.Exercise4;

// Läser in och validerar beställningar från JSON-filer.
public static class OrderRegistration
{
    public static void Run()
    {
        string folder = Path.Combine(
            AppContext.BaseDirectory, "OrderSamples");

        string[] files = Directory.GetFiles(folder, "*.json");

        var validator = new OrderValidator();

        foreach (string file in files)
        {
            AnsiConsole.MarkupLine(
                $"\n[cyan]Fil: {Markup.Escape(Path.GetFileName(file))}[/]");

            try
            {
                string json = File.ReadAllText(file);

                Order? order = JsonSerializer.Deserialize<Order>(json);

                if (order == null)
                {
                    AnsiConsole.MarkupLine(
                        "[red]Beställningen kunde inte läsas in.[/]");

                    continue;
                }

                var result = validator.Validate(order);

                if (result.IsValid)
                {
                    AnsiConsole.MarkupLine(
                        "[green]Beställningen är giltig![/]");

                    AnsiConsole.MarkupLine(
                        $"[green]Totalt belopp: {order.TotalAmount:N2} kr[/]");
                }
                else
                {
                    AnsiConsole.MarkupLine(
                        "[red]Beställningen är ogiltig![/]");

                    foreach (var error in result.Errors)
                    {
                        AnsiConsole.MarkupLine(
                            $"[red]{Markup.Escape(error.PropertyName)}: " +
                            $"{Markup.Escape(error.ErrorMessage)}[/]");
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine(
                    $"[red]Fel: {Markup.Escape(ex.Message)}[/]");
            }
        }
    }
}